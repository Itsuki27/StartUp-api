using System.ComponentModel.DataAnnotations;

namespace StartUp_api.DTOs.Users
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
