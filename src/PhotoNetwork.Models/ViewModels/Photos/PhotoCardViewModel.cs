using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Models.ViewModels.Photos;

// Малката карта на снимка в галерията и в профила.
public class PhotoCardViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string AuthorId { get; set; } = null!;

    public string AuthorName { get; set; } = null!;

    public Visibility Visibility { get; set; }
}
