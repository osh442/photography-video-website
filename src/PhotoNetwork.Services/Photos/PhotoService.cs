using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Enums;
using PhotoNetwork.Models.ViewModels.Photos;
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

    public async Task<int> UploadAsync(string ownerId, UploadPhotoViewModel model, Stream content, string extension)
    {
        var filePath = await _storage.SaveAsync(content, extension, PhotosFolder);

        var photo = new Photo
        {
            Title = model.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            GenreId = model.GenreId,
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

    public async Task<string?> GetFilePathAsync(int id, string? viewerId)
    {
        return await VisiblePhotos(viewerId)
            .Where(p => p.Id == id)
            .Select(p => p.FilePath)
            .FirstOrDefaultAsync();
    }

    // Единственото място с правилото кой какво вижда:
    // - публичните снимки, които не са скрити от модератор, вижда всеки;
    // - собственикът вижда всичките си снимки.
    // "Само последователи" ще се добави тук в Етап 3, заедно със следването.
    private IQueryable<Photo> VisiblePhotos(string? viewerId)
    {
        return _db.Photos.Where(p =>
            (p.Visibility == Visibility.Public && !p.IsHidden && !p.Owner.IsBlocked)
            || (viewerId != null && p.OwnerId == viewerId));
    }
}
