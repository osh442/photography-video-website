using PhotoNetwork.Models.ViewModels.Albums;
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

    // Албумите, които гледащият има право да види. Попълват се от IAlbumService.
    public IReadOnlyList<AlbumCardViewModel> Albums { get; set; } = new List<AlbumCardViewModel>();

    public int FollowersCount { get; set; }

    public int FollowingCount { get; set; }

    // Дали гледащият вече следва този автор. Показва Следвай или Спри да следваш.
    public bool IsFollowedByViewer { get; set; }

    // Дали гледащият е собственикът. Показва бутона "Редактирай".
    public bool IsOwner { get; set; }
}
