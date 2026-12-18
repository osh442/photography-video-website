using PhotoNetwork.Models.ViewModels.Comments;

namespace PhotoNetwork.Services.Comments;

public interface ICommentService
{
    // Добавя коментар. Връща false, ако авторът няма право да види снимката.
    Task<bool> AddAsync(string authorId, AddCommentViewModel model);

    // Коментарите под снимка, най-старите първи. viewerId е null за гост.
    // Ако гледащият няма право да види снимката, списъкът е празен.
    Task<IReadOnlyList<CommentViewModel>> GetByPhotoAsync(int photoId, string? viewerId, bool viewerIsModerator);

    // Изтрива коментара. Може авторът му или модератор/администратор.
    // Връща id на снимката, за да се върнем на нея, или null, ако няма право или го няма.
    Task<int?> DeleteAsync(int commentId, string userId, bool isModerator);
}
