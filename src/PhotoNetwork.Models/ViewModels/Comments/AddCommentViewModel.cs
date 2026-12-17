using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Models.ViewModels.Comments;

public class AddCommentViewModel
{
    public int PhotoId { get; set; }

    [Display(Name = "Коментар")]
    [Required(ErrorMessage = "Напишете коментар.")]
    [StringLength(1000, ErrorMessage = "Коментарът може да е до 1000 символа.")]
    public string Text { get; set; } = null!;
}
