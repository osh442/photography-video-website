using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Enums;
using PhotoNetwork.Services.Storage;

namespace PhotoNetwork.Services.Seeding;

public static class DemoContentSeeder
{
    private const int ImageWidth = 480;
    private const int ImageHeight = 320;

    private record DemoPhoto(string Title, string Description, (byte R, byte G, byte B) Top, (byte R, byte G, byte B) Bottom);

    private record DemoAlbum(string OwnerEmail, string Title, string Description, DemoPhoto[] Photos);

    private static readonly DemoAlbum[] DemoAlbums =
    {
        new("anna@photonetwork.test", "Пейзажи", "Снимки от природата.",
            new[]
            {
                new DemoPhoto("Утро в планината", "Първите лъчи над върховете.", (40, 60, 110), (250, 190, 120)),
                new DemoPhoto("Морски залез", "Залез край брега.", (255, 140, 90), (30, 40, 90))
            }),
        new("boris@photonetwork.test", "Улици на София", "Улична фотография.",
            new[]
            {
                new DemoPhoto("Сутрешен трамвай", "Трамвай в мъглата.", (90, 100, 110), (230, 230, 225)),
                new DemoPhoto("Синя врата", "Стара врата в центъра.", (20, 70, 150), (150, 200, 230))
            })
    };

    public static async Task SeedAsync(ApplicationDbContext db, IFileStorage storage)
    {
        foreach (var demo in DemoAlbums)
        {
            var owner = await db.Users.FirstOrDefaultAsync(u => u.Email == demo.OwnerEmail);

            if (owner == null || await db.Albums.AnyAsync(a => a.OwnerId == owner.Id && a.Title == demo.Title))
            {
                continue;
            }

            var album = new Album
            {
                Title = demo.Title,
                Description = demo.Description,
                Visibility = Visibility.Public,
                OwnerId = owner.Id
            };

            foreach (var demoPhoto in demo.Photos)
            {
                var image = PngImage.Create(ImageWidth, ImageHeight, (x, y) => Gradient(demoPhoto, y));
                var filePath = await storage.SaveAsync(new MemoryStream(image), ".png", "photos");

                album.Photos.Add(new Photo
                {
                    Title = demoPhoto.Title,
                    Description = demoPhoto.Description,
                    Visibility = Visibility.Public,
                    OwnerId = owner.Id,
                    FilePath = filePath,
                    ThumbnailPath = filePath
                });
            }

            db.Albums.Add(album);
            await db.SaveChangesAsync();
        }
    }

    private static (byte R, byte G, byte B) Gradient(DemoPhoto photo, int y)
    {
        return (Mix(photo.Top.R, photo.Bottom.R, y), Mix(photo.Top.G, photo.Bottom.G, y), Mix(photo.Top.B, photo.Bottom.B, y));
    }

    private static byte Mix(byte from, byte to, int y)
    {
        return (byte)(from + (to - from) * y / (ImageHeight - 1));
    }
}
