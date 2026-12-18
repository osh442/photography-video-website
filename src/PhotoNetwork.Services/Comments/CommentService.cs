using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Comments;
using PhotoNetwork.Services.Common;

namespace PhotoNetwork.Services.Comments;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _db;

    public CommentService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<bool> AddAsync(string authorId, AddCommentViewModel model)
    {
        // Коментира се само снимка, която авторът може да види.
        var canSeePhoto = await VisibleContent.Photos(_db, authorId).AnyAsync(p => p.Id == model.PhotoId);

        if (!canSeePhoto)
        {
            return false;
        }

        _db.Comments.Add(new Comment
        {
            PhotoId = model.PhotoId,
            AuthorId = authorId,
            Text = model.Text.Trim()
        });

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IReadOnlyList<CommentViewModel>> GetByPhotoAsync(int photoId, string? viewerId, bool viewerIsModerator)
    {
        var photoOwnerId = await VisibleContent.Photos(_db, viewerId)
            .Where(p => p.Id == photoId)
            .Select(p => p.OwnerId)
            .FirstOrDefaultAsync();

        if (photoOwnerId == null)
        {
            return new List<CommentViewModel>();
        }

        return await _db.Comments
            .Where(c => c.PhotoId == photoId && !c.IsHidden && !c.Author.IsBlocked)
            .OrderBy(c => c.CreatedOn)
            .Select(c => new CommentViewModel
            {
                Id = c.Id,
                Text = c.Text,
                CreatedOn = c.CreatedOn,
                AuthorId = c.AuthorId,
                AuthorName = c.Author.Profile != null ? c.Author.Profile.DisplayName : c.Author.UserName!,
                CanDelete = viewerId != null && (c.AuthorId == viewerId || viewerIsModerator),
                CanEdit = viewerId != null && c.AuthorId == viewerId
            })
            .ToListAsync();
    }

    public async Task<int?> EditAsync(int commentId, string userId, string text)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId);

        if (comment == null || !AccessRules.CanEditComment(userId, comment.AuthorId))
        {
            return null;
        }

        comment.Text = text.Trim();
        await _db.SaveChangesAsync();

        return comment.PhotoId;
    }

    public async Task<int?> DeleteAsync(int commentId, string userId, bool isModerator)
    {
        var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId);

        if (comment == null || !AccessRules.CanDeleteComment(userId, comment.AuthorId, isModerator))
        {
            return null;
        }

        // Докладите към коментара не се трият каскадно, затова ги махаме тук.
        _db.Reports.RemoveRange(_db.Reports.Where(r => r.CommentId == commentId));
        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();

        return comment.PhotoId;
    }
}
