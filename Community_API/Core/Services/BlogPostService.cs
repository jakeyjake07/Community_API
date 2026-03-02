using Community_API.Core.Interfaces;
using Community_API.Data.Entities;
using Community_API.Data.Interfaces;
using Community_API.DTOs.BlogPost;

namespace Community_API.Core.Services
{
    public class BlogPostService : IBlogPostService
    {
        private readonly IBlogPostRepo _blogPostRepo;
        private readonly IUserRepo _userRepo;

        public BlogPostService(IBlogPostRepo blogPostRepo, IUserRepo userRepo)
        {
            _blogPostRepo = blogPostRepo;
            _userRepo = userRepo;
        }

        public async Task<BlogPostResponseDto?> CreatePost(CreateBlogPostDto createBlogPostDto, int userId)
        {
            var user = await _userRepo.GetUserById(userId);
            if (user == null)
            {
                return null;
            }

            var post = new BlogPost
            {
                Title = createBlogPostDto.Title,
                Content = createBlogPostDto.Content,
                UserId = userId,
                CategoryId = createBlogPostDto.CategoryId
            };

            var created = await _blogPostRepo.Create(post);

            return new BlogPostResponseDto
            {
                Id = created.Id,
                Title = created.Title,
                Content = created.Content,
                UserId = created.UserId,
                CategoryId = created.CategoryId


            };

        }

        public async Task<bool> DeletePost(int postId, int userId)
        {
            var user = await _userRepo.GetUserById(userId);
            if (user == null)
            {
                return false;
            }

            if (!await _blogPostRepo.UserOwnsPost(postId, userId))
            {
                return false;
            }

            return await _blogPostRepo.Delete(postId);
        }

        public async Task<List<BlogPostResponseDto>> GetAllPosts()
        {
            var posts = await _blogPostRepo.GetAll();
            return posts.Select(p => new BlogPostResponseDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                UserId = p.UserId,
                Username = p.User.Username,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList();
        }

        public async Task<BlogPostResponseDto?> GetPostById(int postId)
        {
            var post = await _blogPostRepo.GetById(postId);
            if (post == null)
            {
                return null;
            }

            return new BlogPostResponseDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                UserId = post.UserId,
                Username = post.User.Username,
                CategoryId = post.CategoryId,
                CategoryName = post.Category.Name
            };
        }

        public async Task<List<BlogPostResponseDto>> GetPostsByCategory(int categoryId)
        {
            var posts = await _blogPostRepo.GetByCategory(categoryId);
            return posts.Select(p => new BlogPostResponseDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                UserId = p.UserId,
                Username = p.User.Username,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList();
        }

        public async Task<List<BlogPostResponseDto>> SearchByTitle(string title)
        {
            var posts = await _blogPostRepo.SearchByTitle(title);
            return posts.Select(p => new BlogPostResponseDto
            {
                Id = p.Id,
                Title = p.Title,
                Content = p.Content,
                UserId = p.UserId,
                Username = p.User.Username,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name
            }).ToList();
        }

        public async Task<BlogPostResponseDto?> UpdatePost(int postId, int userId, UpdateBlogPostDto updateBlogPostDto)
        {
            var user = await _userRepo.GetUserById(userId);
            if (user == null)
            {
                return null;
            }

            if (!await _blogPostRepo.UserOwnsPost(postId, userId))
            {
                return null;
            }

            var post = await _blogPostRepo.GetById(postId);
            if (post == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(updateBlogPostDto.Title))
            {
                post.Title = updateBlogPostDto.Title;
            }
            if (!string.IsNullOrEmpty(updateBlogPostDto.Content))
            {
                post.Content = updateBlogPostDto.Content;
            }
            if (updateBlogPostDto.CategoryId.HasValue)
            {
                post.CategoryId = updateBlogPostDto.CategoryId.Value;
            }

            var updated = await _blogPostRepo.Update(post);

            return new BlogPostResponseDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Content = updated.Content,
                UserId = updated.UserId,
                Username = user.Username,
                CategoryId = updated.CategoryId,
                CategoryName = updated.Category.Name
            };
        }
    }
}
