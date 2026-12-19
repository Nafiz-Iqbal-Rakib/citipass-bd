
using Microsoft.AspNetCore.Mvc;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.BLL.DTOs.Users;
using citipassBD.DTOs.Users;
using citipassBD.DAL.Enums;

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

        // 1. Create User
        [HttpPost]
        public async Task<IActionResult> CreateUser(
            [FromBody] CreateUserDto dto)
        {
            var result = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = result.Id },
                result);
        }

        // 2. Get User By ID
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            var result = await _userService.GetUserByIdAsync(id);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return Ok(result);
        }

        // 3. Get All Users
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUsersAsync();

            return Ok(result);
        }

        // 4. Update User
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateUser(
            long id,
            [FromBody] UpdateUserDto dto)
        {
            var result = await _userService.UpdateUserAsync(id, dto);

            return Ok(result);
        }

        // 5. Update User Status
        [HttpPatch("{id:long}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            long id,
            [FromBody] UpdateUserStatusDto dto)
        {
            if (!Enum.TryParse<UserStatus>(
                dto.Status, true, out var status) ||
                !Enum.IsDefined(typeof(UserStatus), status))
            {
                return BadRequest(new
                {
                    message = "Invalid user status."
                });
            }

            var result = await _userService.UpdateUserStatusAsync(
                id, status);

            if (!result)
            {
                return NotFound(new
                {
                    message = "User not found."
                });
            }

            return NoContent();
        }

        // 6. Assign Roles
        [HttpPost("{id:long}/roles")]
        public async Task<IActionResult> AssignRoles(
            long id,
            [FromBody] AssignRolesDto dto)
        {
            var result = await _userService.AssignRolesAsync(id, dto);

            return Ok(new
            {
                success = result,
                message = result
                    ? "Roles assigned successfully."
                    : "User already has the requested roles."
            });
        }
    }
}
