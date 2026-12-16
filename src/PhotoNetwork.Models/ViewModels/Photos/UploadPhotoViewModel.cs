using System.ComponentModel.DataAnnotations;
using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Models.ViewModels.Photos;

// Текстовите полета на формата. Самият файл идва отделно в контролера.
public class UploadPhotoViewModel
{
    [Display(Name = "Заглавие")]
    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(100, ErrorMessage = "Заглавието може да е до 100 символа.")]
    public string Title { get; set; } = null!;

    [Display(Name = "Описание")]
    [StringLength(1000, ErrorMessage = "Описанието може да е до 1000 символа.")]
    public string? Description { get; set; }

    [Display(Name = "Жанр")]
    public int? GenreId { get; set; }

    [Display(Name = "Албум")]
    public int? AlbumId { get; set; }

    [Display(Name = "Кой може да я вижда")]
    [EnumDataType(typeof(Visibility), ErrorMessage = "Изберете кой може да вижда снимката.")]
    public Visibility Visibility { get; set; } = Visibility.Public;
}
