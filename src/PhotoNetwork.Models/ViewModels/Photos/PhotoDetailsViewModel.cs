using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Models.ViewModels.Photos;

public class PhotoDetailsViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? GenreName { get; set; }

    public DateTime UploadedOn { get; set; }

    public string AuthorId { get; set; } = null!;

    public string AuthorName { get; set; } = null!;

    public Visibility Visibility { get; set; }

    public bool IsOwner { get; set; }
}
