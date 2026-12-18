using System.Security.Claims;
using PhotoNetwork.Data.Constants;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Services.Common;

namespace PhotoNetwork.Tests;

public class AccessRulesTests
{
    [Fact]
    public void CanSignIn_BlockedUser_ReturnsFalse()
    {
        var user = new ApplicationUser { IsBlocked = true };

        Assert.False(AccessRules.CanSignIn(user));
    }

    [Fact]
    public void CanSignIn_ActiveUser_ReturnsTrue()
    {
        var user = new ApplicationUser { IsBlocked = false };

        Assert.True(AccessRules.CanSignIn(user));
    }

    [Fact]
    public void IsModerator_ModeratorRole_ReturnsTrue()
    {
        var principal = PrincipalWithRole(RoleNames.Moderator);

        Assert.True(AccessRules.IsModerator(principal));
    }

    [Fact]
    public void IsModerator_AdministratorRole_ReturnsTrue()
    {
        var principal = PrincipalWithRole(RoleNames.Administrator);

        Assert.True(AccessRules.IsModerator(principal));
    }

    [Fact]
    public void IsModerator_PhotographerRole_ReturnsFalse()
    {
        var principal = PrincipalWithRole(RoleNames.Photographer);

        Assert.False(AccessRules.IsModerator(principal));
    }

    [Fact]
    public void IsModerator_AnonymousUser_ReturnsFalse()
    {
        Assert.False(AccessRules.IsModerator(new ClaimsPrincipal(new ClaimsIdentity())));
    }

    [Fact]
    public void CanDeleteComment_Author_ReturnsTrue()
    {
        Assert.True(AccessRules.CanDeleteComment("user-1", "user-1", isModerator: false));
    }

    [Fact]
    public void CanDeleteComment_OtherUserWithoutRole_ReturnsFalse()
    {
        Assert.False(AccessRules.CanDeleteComment("user-2", "user-1", isModerator: false));
    }

    [Fact]
    public void CanDeleteComment_Moderator_ReturnsTrue()
    {
        Assert.True(AccessRules.CanDeleteComment("mod-1", "user-1", isModerator: true));
    }

    [Fact]
    public void CanEditComment_Author_ReturnsTrue()
    {
        Assert.True(AccessRules.CanEditComment("user-1", "user-1"));
    }

    [Fact]
    public void CanEditComment_Moderator_ReturnsFalse()
    {
        Assert.False(AccessRules.CanEditComment("mod-1", "user-1"));
    }

    [Fact]
    public void CanDeletePhoto_Owner_ReturnsTrue()
    {
        Assert.True(AccessRules.CanDeletePhoto("user-1", "user-1", isModerator: false));
    }

    [Fact]
    public void CanDeletePhoto_OtherUserWithoutRole_ReturnsFalse()
    {
        Assert.False(AccessRules.CanDeletePhoto("user-2", "user-1", isModerator: false));
    }

    [Fact]
    public void CanDeletePhoto_Moderator_ReturnsTrue()
    {
        Assert.True(AccessRules.CanDeletePhoto("mod-1", "user-1", isModerator: true));
    }

    private static ClaimsPrincipal PrincipalWithRole(string role)
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, role) }, "test");
        return new ClaimsPrincipal(identity);
    }
}
