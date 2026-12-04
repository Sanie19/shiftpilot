using ShiftPilot.UserService.Models;
using ShiftPilot.UserService.DTOs;

namespace ShiftPilot.UserService.Services
{
    public class UserManagementService
    {
        private readonly List<User> _users = new();
        private readonly object _lock = new();
        private int _nextId = 1;

        public List<User> GetAllUsers()
        {
            lock (_lock)
            {
                return _users.ToList();
            }
        }

        public User? GetUserById(int id)
        {
            lock (_lock)
            {
                return _users.FirstOrDefault(u => u.Id == id);
            }
        }

        public User? CreateUser(CreateUserDto dto)
        {
            lock (_lock)
            {
                if (_users.Any(u =>
                    u.Email.Equals(dto.Email,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    return null;
                }

                var user = new User
                {
                    Id = _nextId++,
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Email = dto.Email,
                    Role = "Employee",
                    IsActive = true
                };

                _users.Add(user);

                return user;
            }
        }
    }
}