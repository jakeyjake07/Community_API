using Community_API.Data.Entities;

namespace Community_API.Data.Interfaces
{
    public interface ICommentRepo
    {
        Task<Comment> Create(Comment comment);
        Task<List<Comment>> GetByPostId(int postId);
    }
}
