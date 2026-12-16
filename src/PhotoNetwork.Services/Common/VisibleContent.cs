using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Services.Common;

// Единственото място с правилото кой какво вижда.
// viewerId е Id на влезлия потребител или null за гост.
// - публичното съдържание на неблокирани автори вижда всеки;
// - собственикът вижда всичко свое.
public static class VisibleContent
{
    public static IQueryable<Photo> Photos(ApplicationDbContext db, string? viewerId)
    {
        return db.Photos.Where(p =>
            (p.Visibility == Visibility.Public && !p.IsHidden && !p.Owner.IsBlocked)
            || (viewerId != null && p.OwnerId == viewerId));
    }

    public static IQueryable<Album> Albums(ApplicationDbContext db, string? viewerId)
    {
        return db.Albums.Where(a =>
            (a.Visibility == Visibility.Public && !a.Owner.IsBlocked)
            || (viewerId != null && a.OwnerId == viewerId));
    }
}
