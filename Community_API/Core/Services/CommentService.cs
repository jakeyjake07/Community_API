using Community_API.Core.Interfaces;
using Community_API.Data.Entities;
using Community_API.Data.Interfaces;
using Community_API.DTOs.Comment;

namespace Community_API.Core.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepo _commentRepo;
        private readonly IUserRepo _userRepo;
        private readonly IBlogPostRepo _blogPostRepo;

        public CommentService(ICommentRepo commentRepo, IUserRepo userRepo, IBlogPostRepo blogPostRepo)
        {
            _commentRepo = commentRepo;
            _userRepo = userRepo;
            _blogPostRepo = blogPostRepo;
        }

        public async Task<CommentResponseDto?> AddComment(int userId, CreateCommentDto dto)
        {
            var user = await _userRepo.GetUserById(userId);
            if (user == null)
            {
                return null;
            }

            var post = await _blogPostRepo.GetById(dto.BlogPostId);
            if (post == null)
            {
                return null;
            }

            if (post.UserId == userId)
            {
                return null;
            }

            var comment = new Comment
            {
                Content = dto.Content,
                UserId = userId,
                BlogPostId = dto.BlogPostId,

            };

            var created = await _commentRepo.Create(comment);

            return new CommentResponseDto
            {
                Id = created.Id,
                BlogPostId = created.BlogPostId,
                Content = created.Content,
                UserId = created.UserId,
                Username = user.Username
            };
        }

        public async Task<List<CommentResponseDto>> GetCommentsByPostId(int postId)
        {
            var comments = await _commentRepo.GetByPostId(postId);
            return comments.Select(c => new CommentResponseDto
            {
                Id = c.Id,
                BlogPostId = c.BlogPostId,
                Content = c.Content,
                UserId = c.UserId,
                Username = c.User.Username
            }).ToList();
        }
    }
}
