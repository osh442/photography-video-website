namespace PhotoNetwork.Models.ViewModels.Profiles;

public class ProfileViewModel
{
    public string UserId { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string? Bio { get; set; }

    public DateTime MemberSince { get; set; }

    public int PhotoCount { get; set; }

    // Дали гледащият е собственикът. Показва бутона "Редактирай".
    public bool IsOwner { get; set; }
}
