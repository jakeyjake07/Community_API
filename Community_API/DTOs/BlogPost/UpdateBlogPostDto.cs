namespace Community_API.DTOs.BlogPost
{
    public class UpdateBlogPostDto
    {
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int? CategoryId { get; set; }
    }
}
