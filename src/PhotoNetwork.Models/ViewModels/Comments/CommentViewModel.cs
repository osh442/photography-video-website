namespace PhotoNetwork.Models.ViewModels.Comments;

public class CommentViewModel
{
    public int Id { get; set; }

    public string Text { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string AuthorId { get; set; } = null!;

    public string AuthorName { get; set; } = null!;

    // Авторът на коментара и модератор или администратор могат да го изтрият.
    public bool CanDelete { get; set; }

    // Само авторът може да редактира коментара си.
    public bool CanEdit { get; set; }
}
