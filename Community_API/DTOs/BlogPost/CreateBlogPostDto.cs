using System.ComponentModel.DataAnnotations;

namespace Community_API.DTOs.BlogPost
{
    public class CreateBlogPostDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

    }
}
