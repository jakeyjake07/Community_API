using Community_API.DTOs.Comment;

namespace Community_API.Core.Interfaces
{
    public interface ICommentService
    {
        Task<CommentResponseDto?> AddComment(int userId, CreateCommentDto dto);
        Task<List<CommentResponseDto>> GetCommentsByPostId(int postId);
    }
}
