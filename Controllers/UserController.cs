
using citipassBD.BLL.DTOs.Users;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Enums;
using citipassBD.DTOs.Users;
using Microsoft.AspNetCore.Mvc;

namespace citipassBD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> CreateUser(
            [FromBody] CreateUserDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = result.Id },
                result
            );
        }

        // GET: api/User
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }

        // GET: api/User/{id}
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found."
                });
            }

            return Ok(user);
        }

        // PUT: api/User/{id}
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateUser(
            long id,
            [FromBody] UpdateUserDto dto)
        {
            var updatedUser = await _userService.UpdateUserAsync(
                id,
                dto
            );

            return Ok(updatedUser);
        }

        // PATCH: api/User/{id}/status
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            long id,
            [FromBody] UpdateUserStatusDto dto)
        {
            if (!Enum.TryParse<UserStatus>(
                dto.Status,
                true,
                out var status) ||
                !Enum.IsDefined(typeof(UserStatus), status))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid user status."
                });
            }

            var updated = await _userService.UpdateUserStatusAsync(
                id,
                status
            );

            if (!updated)
            {
                return NotFound(new
                {
                    success = false,
                    message = "User not found or status was not updated."
                });
            }

            return Ok(new
            {
                success = true,
                message = "User status updated successfully."
            });
        }

        // POST: api/User/{id}/roles
        [HttpPost("{id:long}/roles")]
        public async Task<IActionResult> AssignRoles(
            long id,
            [FromBody] AssignRolesDto dto)
        {
            var assigned = await _userService.AssignRolesAsync(
                id,
                dto
            );

            if (!assigned)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Roles could not be assigned."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Roles assigned successfully."
            });
        }
    }
}
