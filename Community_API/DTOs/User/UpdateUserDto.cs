using System.ComponentModel.DataAnnotations;

namespace Community_API.DTOs.User
{
    public class UpdateUserDto
    {
        [MaxLength(50)]
        public string? Username { get; set; }
        [MinLength(3)]
        public string? Password { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }
}
