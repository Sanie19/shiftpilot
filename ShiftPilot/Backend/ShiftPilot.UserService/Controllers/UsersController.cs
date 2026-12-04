using Microsoft.AspNetCore.Mvc;
using ShiftPilot.UserService.DTOs;
using ShiftPilot.UserService.Services;

namespace ShiftPilot.UserService.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserManagementService _userService;

        public UsersController(
            UserManagementService userService)
        {
            _userService = userService;
        }

        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                service = "User Service",
                status = "Running"
            });
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            return Ok(_userService.GetAllUsers());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            var user = _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

        [HttpPost]
        public IActionResult CreateUser(CreateUserDto dto)
        {
            var user = _userService.CreateUser(dto);

            if (user == null)
            {
                return Conflict("Email already exists.");
            }

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.Id },
                user
            );
        }
    }
}