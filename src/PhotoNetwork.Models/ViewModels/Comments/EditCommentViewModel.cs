using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Models.ViewModels.Comments;

public class EditCommentViewModel
{
    public int Id { get; set; }

    public int PhotoId { get; set; }

    [Display(Name = "Коментар")]
    [Required(ErrorMessage = "Коментарът не може да е празен.")]
    [StringLength(1000, ErrorMessage = "Коментарът може да е до 1000 символа.")]
    public string Text { get; set; } = null!;
}
