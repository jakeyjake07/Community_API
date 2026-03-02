using Community_API.Data.Entities;

namespace Community_API.Data.Interfaces
{
    public interface IBlogPostRepo
    {
        Task<BlogPost?> GetById(int id);
        Task<List<BlogPost>> GetAll();
        Task<List<BlogPost>> SearchByTitle(string title);
        Task<List<BlogPost>> GetByCategory(int categoryId);
        Task<BlogPost> Create(BlogPost post);
        Task<BlogPost> Update(BlogPost post);
        Task<bool> Delete(int id);
        Task<bool> UserOwnsPost(int postId, int userId);
    }
}
