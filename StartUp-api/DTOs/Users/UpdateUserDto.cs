using System.ComponentModel.DataAnnotations;

namespace StartUp_api.DTOs.Users
{
    public class UpdateUserDto
    {
        [MaxLength(50)]
        public string? FirstName { get; set; }

        [MaxLength(50)]
        public string? LastName { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
    }
}
