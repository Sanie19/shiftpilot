using System.ComponentModel.DataAnnotations;

namespace ShiftPilot.UserService.DTOs
{
    public class CreateUserDto
    {
        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";
    }
}