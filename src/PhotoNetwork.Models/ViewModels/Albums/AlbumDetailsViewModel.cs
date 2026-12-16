using PhotoNetwork.Data.Enums;
using PhotoNetwork.Models.ViewModels.Photos;

namespace PhotoNetwork.Models.ViewModels.Albums;

public class AlbumDetailsViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public Visibility Visibility { get; set; }

    public string OwnerId { get; set; } = null!;

    public string OwnerName { get; set; } = null!;

    public bool IsOwner { get; set; }

    // Само снимките, които гледащият има право да види.
    public IReadOnlyList<PhotoCardViewModel> Photos { get; set; } = new List<PhotoCardViewModel>();
}
