using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;

namespace PhotoNetwork.Services.Follows;

public class FollowService : IFollowService
{
    private readonly ApplicationDbContext _db;

    public FollowService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> FollowAsync(string followerId, string followedId)
    {
        if (followerId == followedId)
        {
            return false;
        }

        var authorExists = await _db.Users.AnyAsync(u => u.Id == followedId && !u.IsBlocked);
        var alreadyFollowing = await _db.Follows.AnyAsync(f => f.FollowerId == followerId && f.FollowedId == followedId);

        if (!authorExists || alreadyFollowing)
        {
            return false;
        }

        _db.Follows.Add(new Follow { FollowerId = followerId, FollowedId = followedId });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnfollowAsync(string followerId, string followedId)
    {
        var follow = await _db.Follows
            .FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FollowedId == followedId);

        if (follow == null)
        {
            return false;
        }

        _db.Follows.Remove(follow);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFollowingAsync(string? viewerId, string authorId)
    {
        if (viewerId == null)
        {
            return false;
        }

        return await _db.Follows.AnyAsync(f => f.FollowerId == viewerId && f.FollowedId == authorId);
    }

    public async Task<int> CountFollowersAsync(string userId)
    {
        return await _db.Follows.CountAsync(f => f.FollowedId == userId);
    }

    public async Task<int> CountFollowingAsync(string userId)
    {
        return await _db.Follows.CountAsync(f => f.FollowerId == userId);
    }
}
