using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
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
}
