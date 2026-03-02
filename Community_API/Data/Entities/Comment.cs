using System.ComponentModel.DataAnnotations;

namespace Community_API.Data.Entities
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BlogPostId { get; set; }


        public User? User { get; set; }
        public BlogPost? BlogPost { get; set; }
    }
}
