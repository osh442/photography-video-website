using System.Security.Claims;
using PhotoNetwork.Data.Constants;
using PhotoNetwork.Data.Entities;

namespace PhotoNetwork.Services.Common;

public static class AccessRules
{
    public static bool CanSignIn(ApplicationUser user)
    {
        return !user.IsBlocked;
    }

    public static bool IsModerator(ClaimsPrincipal user)
    {
        return user.IsInRole(RoleNames.Moderator) || user.IsInRole(RoleNames.Administrator);
    }

    public static bool CanDeleteComment(string userId, string authorId, bool isModerator)
    {
        return isModerator || userId == authorId;
    }

    public static bool CanEditComment(string userId, string authorId)
    {
        return userId == authorId;
    }

    public static bool CanDeletePhoto(string userId, string ownerId, bool isModerator)
    {
        return isModerator || userId == ownerId;
    }
}
