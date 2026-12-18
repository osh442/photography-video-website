using PhotoNetwork.Data.Enums;
using PhotoNetwork.Models.ViewModels.Comments;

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

    public bool IsModerator { get; set; }

    // Попълват се от ICommentService.
    public IReadOnlyList<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();
}
