using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Models.ViewModels.Albums;

// Албум в списъка на профила.
public class AlbumCardViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public Visibility Visibility { get; set; }

    // Колко снимки в албума гледащият има право да види.
    public int PhotoCount { get; set; }

    // Първата видима снимка е корица. null, ако няма видими снимки.
    public int? CoverPhotoId { get; set; }
}
