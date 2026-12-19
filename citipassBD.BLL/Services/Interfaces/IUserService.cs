using citipassBD.BLL.DTOs.Users;
using citipassBD.DAL.Enums;
using citipassBD.DTOs.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace citipassBD.BLL.Services.Interfaces
{
    public interface IUserService
    {
        // Create user
        Task<UserResponseDto> CreateUserAsync(CreateUserDto dto);

        // Get user by ID
        Task<UserResponseDto?> GetUserByIdAsync(long userId);

        // Get all users
        Task<IReadOnlyList<UserResponseDto>> GetAllUsersAsync();

        // Update user information
        Task<UserResponseDto> UpdateUserAsync(long userId,UpdateUserDto dto);

        // Update user status
        Task<bool> UpdateUserStatusAsync(long userId, UserStatus status);

        // Assign role to user
        Task<bool> AssignRolesAsync(long userId,AssignRolesDto dto);
    }
}