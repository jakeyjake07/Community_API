using Community_API.Data.Entities;
using Community_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Community_API.Data.Repos
{
    public class CommentRepo : ICommentRepo
    {
        private readonly AppDbContext _context;

        public CommentRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Comment> Create(Comment comment)
        {
            _context.Comments.Add(comment);

            await _context.SaveChangesAsync();
            return comment;
        }

        public async Task<List<Comment>> GetByPostId(int postId)
        {
            return await _context.Comments
                .Include(c => c.User)
                .Where(c => c.BlogPostId == postId)
                .ToListAsync();
        }
    }
}
