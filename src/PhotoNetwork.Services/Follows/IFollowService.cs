namespace PhotoNetwork.Services.Follows;

public interface IFollowService
{
    // Следва автора. Връща false, ако е същият човек, авторът го няма или е блокиран,
    // или вече го следва.
    Task<bool> FollowAsync(string followerId, string followedId);

    // Спира да следва. Връща false, ако не го е следвал.
    Task<bool> UnfollowAsync(string followerId, string followedId);

    // viewerId е null за гост - тогава отговорът е false.
    Task<bool> IsFollowingAsync(string? viewerId, string authorId);

    Task<int> CountFollowersAsync(string userId);

    Task<int> CountFollowingAsync(string userId);
}
