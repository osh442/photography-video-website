using PhotoNetwork.Models.ViewModels.Photos;

namespace PhotoNetwork.Models.ViewModels.Profiles;

public class ProfileViewModel
{
    public string UserId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string? Bio { get; set; }

    public DateTime MemberSince { get; set; }

    // Снимките, които гледащият има право да види. Попълват се от IPhotoService.
    public IReadOnlyList<PhotoCardViewModel> Photos { get; set; } = new List<PhotoCardViewModel>();

    // Дали гледащият е собственикът. Показва бутона "Редактирай".
    public bool IsOwner { get; set; }
}
