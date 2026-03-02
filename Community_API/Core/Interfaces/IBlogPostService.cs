using Community_API.DTOs.BlogPost;

namespace Community_API.Core.Interfaces
{
    public interface IBlogPostService
    {
        Task<BlogPostResponseDto?> CreatePost(CreateBlogPostDto createBlogPostDto, int userId);
        Task<BlogPostResponseDto?> UpdatePost(int postId, int userId, UpdateBlogPostDto updateBlogPostDto);
        Task<bool> DeletePost(int postId, int userId);
        Task<BlogPostResponseDto?> GetPostById(int postId);
        Task<List<BlogPostResponseDto>> GetAllPosts();
        Task<List<BlogPostResponseDto>> SearchByTitle(string title);
        Task<List<BlogPostResponseDto>> GetPostsByCategory(int categoryId);
    }
}
