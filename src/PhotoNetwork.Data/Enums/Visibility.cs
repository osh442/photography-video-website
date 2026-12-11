using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Data.Enums;

// Display.Name е текстът, който потребителят вижда в падащото меню.
public enum Visibility
{
    [Display(Name = "Всички")]
    Public = 0,

    [Display(Name = "Само последователите ми")]
    FollowersOnly = 1,

    [Display(Name = "Само аз")]
    Private = 2
}
