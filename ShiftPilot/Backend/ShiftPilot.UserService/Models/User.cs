namespace ShiftPilot.UserService.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Role { get; set; } = "Employee";

        public bool IsActive { get; set; } = true;
    }
}