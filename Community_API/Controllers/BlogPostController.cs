using Community_API.Core.Interfaces;
using Community_API.DTOs.BlogPost;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Community_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostController : ControllerBase
    {
        private readonly IBlogPostService _blogPostService;

        public BlogPostController(IBlogPostService blogPostService)
        {
            _blogPostService = blogPostService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllPosts()
        {
            var posts = await _blogPostService.GetAllPosts();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPostById(int id)
        {
            var post = await _blogPostService.GetPostById(id);
            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByTitle(string title)
        {
            var posts = await _blogPostService.SearchByTitle(title);
            return Ok(posts);

        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetPostsByCategory(int categoryId)
        {
            var posts = await _blogPostService.GetPostsByCategory(categoryId);
            return Ok(posts);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreatePost(CreateBlogPostDto createBlogPostDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            var post = await _blogPostService.CreatePost(createBlogPostDto, int.Parse(userId));
            if (post == null)
            {
                return BadRequest("User not found");
            }

            return Ok(post);

        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdatePost(int id, UpdateBlogPostDto updateBlogPostDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();

            }

            var post = await _blogPostService.UpdatePost(id, int.Parse(userId), updateBlogPostDto);
            if (post == null)
            {

                return Unauthorized("You can only update your own posts");
            }
            return Ok(post);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeletePost(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {

                return Unauthorized();
            }

            var result = await _blogPostService.DeletePost(id, int.Parse(userId));
            if (!result)
            {

                return Unauthorized("You can only delete your own posts");
            }
            return NoContent();
        }

    }

}