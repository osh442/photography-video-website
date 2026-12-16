using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Albums;
using PhotoNetwork.Models.ViewModels.Photos;
using PhotoNetwork.Services.Common;

namespace PhotoNetwork.Services.Albums;

public class AlbumService : IAlbumService
{
    private readonly ApplicationDbContext _db;

    public AlbumService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<int> CreateAsync(string ownerId, AlbumFormViewModel model)
    {
        var album = new Album
        {
            Title = model.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            Visibility = model.Visibility,
            OwnerId = ownerId
        };

        _db.Albums.Add(album);
        await _db.SaveChangesAsync();

        return album.Id;
    }

    public async Task<IReadOnlyList<AlbumCardViewModel>> GetByOwnerAsync(string ownerId, string? viewerId)
    {
        return await VisibleContent.Albums(_db, viewerId)
            .Where(a => a.OwnerId == ownerId)
            .OrderByDescending(a => a.CreatedOn)
            .Select(a => new AlbumCardViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Visibility = a.Visibility,
                PhotoCount = VisibleContent.Photos(_db, viewerId).Count(p => p.AlbumId == a.Id),
                CoverPhotoId = VisibleContent.Photos(_db, viewerId)
                    .Where(p => p.AlbumId == a.Id)
                    .OrderBy(p => p.UploadedOn)
                    .Select(p => (int?)p.Id)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

    public async Task<AlbumDetailsViewModel?> GetDetailsAsync(int id, string? viewerId)
    {
        var album = await VisibleContent.Albums(_db, viewerId)
            .Where(a => a.Id == id)
            .Select(a => new AlbumDetailsViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                Visibility = a.Visibility,
                OwnerId = a.OwnerId,
                OwnerName = a.Owner.Profile != null ? a.Owner.Profile.DisplayName : a.Owner.UserName!,
                IsOwner = a.OwnerId == viewerId
            })
            .FirstOrDefaultAsync();

        if (album == null)
        {
            return null;
        }

        album.Photos = await VisibleContent.Photos(_db, viewerId)
            .Where(p => p.AlbumId == id)
            .OrderByDescending(p => p.UploadedOn)
            .Select(p => new PhotoCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                AuthorId = p.OwnerId,
                AuthorName = album.OwnerName,
                Visibility = p.Visibility
            })
            .ToListAsync();

        return album;
    }

    public async Task<AlbumFormViewModel?> GetForEditAsync(int id, string ownerId)
    {
        return await _db.Albums
            .Where(a => a.Id == id && a.OwnerId == ownerId)
            .Select(a => new AlbumFormViewModel
            {
                Title = a.Title,
                Description = a.Description,
                Visibility = a.Visibility
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(int id, string ownerId, AlbumFormViewModel model)
    {
        var album = await _db.Albums.FirstOrDefaultAsync(a => a.Id == id && a.OwnerId == ownerId);

        if (album == null)
        {
            return false;
        }

        album.Title = model.Title.Trim();
        album.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        album.Visibility = model.Visibility;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var album = await _db.Albums.FirstOrDefaultAsync(a => a.Id == id && a.OwnerId == ownerId);

        if (album == null)
        {
            return false;
        }

        // Връзката Photo.AlbumId е SetNull, затова снимките остават.
        _db.Albums.Remove(album);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IReadOnlyList<AlbumOptionViewModel>> GetOptionsAsync(string ownerId)
    {
        return await _db.Albums
            .Where(a => a.OwnerId == ownerId)
            .OrderBy(a => a.Title)
            .Select(a => new AlbumOptionViewModel { Id = a.Id, Title = a.Title })
            .ToListAsync();
    }
}
