using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Enums;
using PhotoNetwork.Models.ViewModels.Photos;
using PhotoNetwork.Services.Common;
using PhotoNetwork.Services.Storage;

namespace PhotoNetwork.Services.Photos;

public class PhotoService : IPhotoService
{
    private const string PhotosFolder = "photos";

    private readonly ApplicationDbContext _db;
    private readonly IFileStorage _storage;

    public PhotoService(ApplicationDbContext db, IFileStorage storage)
    {
        _db = db;
        _storage = storage;
    }

    // Записва файла и снимката в базата. extension е вече проверено от ImageFileChecker.
    private async Task<int> SavePhotoAsync(string ownerId, UploadPhotoViewModel model, Stream content, string extension)
    {
        var filePath = await _storage.SaveAsync(content, extension, PhotosFolder);

        var photo = new Photo
        {
            Title = model.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            GenreId = model.GenreId,
            AlbumId = model.AlbumId,
            Visibility = model.Visibility,
            OwnerId = ownerId,
            FilePath = filePath,
            // Засега малката снимка е същият файл. Истинско умаляване - в Етап 3.
            ThumbnailPath = filePath
        };

        _db.Photos.Add(photo);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch
        {
            // Ако записът в базата не успее, махаме файла, за да не остане излишен.
            _storage.Delete(filePath);
            throw;
        }

        return photo.Id;
    }

    public async Task<UploadResult> UploadAsync(string ownerId, UploadPhotoViewModel model, string fileName, long length, Stream content)
    {
        if (model.GenreId != null && !await _db.Genres.AnyAsync(g => g.Id == model.GenreId))
        {
            return UploadResult.Failure(nameof(model.GenreId), "Изберете жанр от списъка.");
        }

        // Снимка може да се добави само в собствен албум.
        if (model.AlbumId != null && !await _db.Albums.AnyAsync(a => a.Id == model.AlbumId && a.OwnerId == ownerId))
        {
            return UploadResult.Failure(nameof(model.AlbumId), "Изберете албум от списъка.");
        }

        if (length == 0)
        {
            return UploadResult.Failure("file", "Изберете снимка.");
        }

        if (length > ImageFileChecker.MaxSizeInBytes)
        {
            return UploadResult.Failure("file", "Снимката трябва да е до 10 MB.");
        }

        if (!ImageFileChecker.HasAllowedExtension(fileName))
        {
            return UploadResult.Failure("file", "Позволени са само .jpg, .jpeg и .png файлове.");
        }

        var extension = ImageFileChecker.DetectExtension(content);

        if (extension == null)
        {
            return UploadResult.Failure("file", "Файлът не е истинска JPG или PNG снимка.");
        }

        var photoId = await SavePhotoAsync(ownerId, model, content, extension);
        return UploadResult.Success(photoId);
    }

    public async Task<IReadOnlyList<GenreViewModel>> GetGenresAsync()
    {
        return await _db.Genres
            .OrderBy(g => g.Name)
            .Select(g => new GenreViewModel { Id = g.Id, Name = g.Name })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PhotoCardViewModel>> GetPublicAsync(int count)
    {
        return await VisiblePhotos(viewerId: null)
            .OrderByDescending(p => p.UploadedOn)
            .Take(count)
            .Select(p => new PhotoCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                AuthorId = p.OwnerId,
                AuthorName = p.Owner.Profile != null ? p.Owner.Profile.DisplayName : p.Owner.UserName!,
                Visibility = p.Visibility
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PhotoCardViewModel>> GetFeedAsync(string userId, int count)
    {
        return await VisiblePhotos(userId)
            .Where(p => _db.Follows.Any(f => f.FollowerId == userId && f.FollowedId == p.OwnerId))
            .OrderByDescending(p => p.UploadedOn)
            .Take(count)
            .Select(p => new PhotoCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                AuthorId = p.OwnerId,
                AuthorName = p.Owner.Profile != null ? p.Owner.Profile.DisplayName : p.Owner.UserName!,
                Visibility = p.Visibility
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PhotoCardViewModel>> GetByOwnerAsync(string ownerId, string? viewerId)
    {
        return await VisiblePhotos(viewerId)
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.UploadedOn)
            .Select(p => new PhotoCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                AuthorId = p.OwnerId,
                AuthorName = p.Owner.Profile != null ? p.Owner.Profile.DisplayName : p.Owner.UserName!,
                Visibility = p.Visibility
            })
            .ToListAsync();
    }

    public async Task<PhotoDetailsViewModel?> GetDetailsAsync(int id, string? viewerId)
    {
        return await VisiblePhotos(viewerId)
            .Where(p => p.Id == id)
            .Select(p => new PhotoDetailsViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                GenreName = p.Genre != null ? p.Genre.Name : null,
                UploadedOn = p.UploadedOn,
                AuthorId = p.OwnerId,
                AuthorName = p.Owner.Profile != null ? p.Owner.Profile.DisplayName : p.Owner.UserName!,
                Visibility = p.Visibility,
                IsOwner = p.OwnerId == viewerId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PhotoFile?> OpenFileAsync(int id, string? viewerId)
    {
        var path = await VisiblePhotos(viewerId)
            .Where(p => p.Id == id)
            .Select(p => p.FilePath)
            .FirstOrDefaultAsync();

        var content = path == null ? null : _storage.OpenRead(path);

        if (content == null)
        {
            return null;
        }

        return new PhotoFile
        {
            Content = content,
            ContentType = path!.EndsWith(".png") ? "image/png" : "image/jpeg"
        };
    }

    public async Task<EditPhotoViewModel?> GetForEditAsync(int id, string ownerId)
    {
        return await _db.Photos
            .Where(p => p.Id == id && p.OwnerId == ownerId)
            .Select(p => new EditPhotoViewModel
            {
                Title = p.Title,
                Description = p.Description,
                GenreId = p.GenreId,
                AlbumId = p.AlbumId,
                Visibility = p.Visibility
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(int id, string ownerId, EditPhotoViewModel model)
    {
        var photo = await _db.Photos.FirstOrDefaultAsync(p => p.Id == id && p.OwnerId == ownerId);

        if (photo == null)
        {
            return false;
        }

        if (model.GenreId != null && !await _db.Genres.AnyAsync(g => g.Id == model.GenreId))
        {
            return false;
        }

        if (model.AlbumId != null && !await _db.Albums.AnyAsync(a => a.Id == model.AlbumId && a.OwnerId == ownerId))
        {
            return false;
        }

        photo.Title = model.Title.Trim();
        photo.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        photo.GenreId = model.GenreId;
        photo.AlbumId = model.AlbumId;
        photo.Visibility = model.Visibility;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string userId, bool isModerator)
    {
        var photo = await _db.Photos.FirstOrDefaultAsync(p => p.Id == id);

        if (photo == null || !AccessRules.CanDeletePhoto(userId, photo.OwnerId, isModerator))
        {
            return false;
        }

        // Сигналите към снимката не се трият каскадно в базата, затова ги махаме тук.
        var reports = _db.Reports.Where(r => r.PhotoId == id);
        _db.Reports.RemoveRange(reports);

        _db.Photos.Remove(photo);
        await _db.SaveChangesAsync();

        // Файлът се трие след базата: ако записът пропадне, снимката остава цяла.
        _storage.Delete(photo.FilePath);
        return true;
    }

    private IQueryable<Photo> VisiblePhotos(string? viewerId)
    {
        return VisibleContent.Photos(_db, viewerId);
    }
}
