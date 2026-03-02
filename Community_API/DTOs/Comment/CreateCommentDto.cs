using System.ComponentModel.DataAnnotations;

namespace Community_API.DTOs.Comment
{
    public class CreateCommentDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public int BlogPostId { get; set; }
    }
}
