using Community_API.Data.Entities;
using Community_API.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Community_API.Data.Repos
{
    public class BlogPostRepo : IBlogPostRepo
    {
        private readonly AppDbContext _context;

        public BlogPostRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BlogPost> Create(BlogPost post)
        {
            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task<bool> Delete(int id)
        {
            var post = await _context.BlogPosts.FindAsync(id);
            if (post == null)
            {
                return false;
            }

            _context.BlogPosts.Remove(post);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<BlogPost>> GetAll()
        {
            return await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<List<BlogPost>> GetByCategory(int categoryId)
        {
            return await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<BlogPost?> GetById(int id)
        {
            return await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);


        }

        public async Task<List<BlogPost>> SearchByTitle(string title)
        {
            return await _context.BlogPosts
                .Include(p => p.User)
                .Include(p => p.Category)
                .Where(p => p.Title.Contains(title))
                .ToListAsync();

        }

        public async Task<BlogPost> Update(BlogPost post)
        {
            _context.BlogPosts.Update(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task<bool> UserOwnsPost(int postId, int userId)
        {
            return await _context.BlogPosts
                .AnyAsync(p => p.Id == postId && p.UserId == userId);

        }
    }
}
