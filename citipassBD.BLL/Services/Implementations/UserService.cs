using citipassBD.BLL.DTOs.Users;
using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using citipassBD.DTOs.Users;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace citipassBD.BLL.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUserRepository repo,
            IPasswordHasher<User> passwordHasher)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
        }

        // Convert User entity to safe response DTO
        private static UserResponseDto MapToDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Status = user.Status.ToString(),
                IsEmailVerified = user.IsEmailVerified,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt
            };
        }

        // Validate email address
        private static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            email = email.Trim().ToLowerInvariant();

            if (email.Length > 254)
                throw new ArgumentException("Email is too long.");

            try
            {
                var address = new MailAddress(email);

                if (address.Address != email ||
                    !email.Contains('.'))
                {
                    throw new ArgumentException(
                        "Invalid email address.");
                }
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Invalid email address.");
            }

            return email;
        }

        // 1. Create User
        public async Task<UserResponseDto> CreateUserAsync(
            CreateUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException(
                    "Full name is required.");

            if (dto.FullName.Trim().Length > 200)
                throw new ArgumentException(
                    "Full name cannot exceed 200 characters.");

            string email = ValidateEmail(dto.Email);

            if (string.IsNullOrWhiteSpace(dto.Password) ||
                dto.Password.Length < 8)
            {
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
            }

            if (dto.PhoneNumber?.Trim().Length > 20)
                throw new ArgumentException(
                    "Phone number cannot exceed 20 characters.");

            var existingUser = await _repo.GetByEmailAsync(email);

            if (existingUser != null)
                throw new InvalidOperationException(
                    "A user with this email already exists.");

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber?.Trim(),
                CreatedAt = DateTime.UtcNow,
                IsEmailVerified = false,
                IsMfaEnabled = false
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, dto.Password);

            await _repo.AddAsync(user);
            await _repo.SaveChangesAsync();

            return MapToDto(user);
        }

        // 2. Get User By ID
        public async Task<UserResponseDto?> GetUserByIdAsync(
            long userId)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _repo.GetByIdAsync(userId);

            return user == null ? null : MapToDto(user);
        }

        // 3. Get All Users
        public async Task<IReadOnlyList<UserResponseDto>>
            GetAllUsersAsync()
        {
            var users = await _repo.GetAllAsync();

            return users
                .Select(MapToDto)
                .ToList();
        }

        // 4. Update User
        public async Task<UserResponseDto> UpdateUserAsync(
            long userId,
            UpdateUserDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            ArgumentNullException.ThrowIfNull(dto);

            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException(
                    "Full name is required.");

            if (dto.FullName.Trim().Length > 200)
                throw new ArgumentException(
                    "Full name cannot exceed 200 characters.");

            if (dto.PhoneNumber?.Trim().Length > 20)
                throw new ArgumentException(
                    "Phone number cannot exceed 20 characters.");

            string email = ValidateEmail(dto.Email);

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            bool emailChanged = !string.Equals(
                user.Email,
                email,
                StringComparison.OrdinalIgnoreCase);

            if (emailChanged)
            {
                var existingUser =
                    await _repo.GetByEmailAsync(email);

                if (existingUser != null &&
                    existingUser.Id != userId)
                {
                    throw new InvalidOperationException(
                        "Another user already uses this email.");
                }

                user.IsEmailVerified = false;
            }

            user.FullName = dto.FullName.Trim();
            user.Email = email;
            user.PhoneNumber = dto.PhoneNumber?.Trim();
            user.UpdatedAt = DateTime.UtcNow;

            _repo.Update(user);
            await _repo.SaveChangesAsync();

            return MapToDto(user);
        }

        // 5. Update User Status
        public async Task<bool> UpdateUserStatusAsync(
            long userId,
            UserStatus status)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (!Enum.IsDefined(typeof(UserStatus), status))
                throw new ArgumentException("Invalid user status.");

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
                return false;

            user.Status = status;
            user.UpdatedAt = DateTime.UtcNow;

            _repo.Update(user);
            await _repo.SaveChangesAsync();

            return true;
        }

        // 6. Assign roles to a user
        public async Task<bool> AssignRolesAsync(
            long userId,
            AssignRolesDto dto)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user ID.");

            ArgumentNullException.ThrowIfNull(dto);

            if (dto.RoleIds == null || dto.RoleIds.Count == 0)
                throw new ArgumentException(
                    "At least one role is required.");

            if (dto.RoleIds.Any(id => id <= 0))
                throw new ArgumentException(
                    "Invalid role ID.");

            // Get user with existing roles
            var user = await _repo.GetWithRolesAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            // Remove duplicate role IDs from request
            var requestedRoleIds = dto.RoleIds.Distinct().ToList();

            // Validate all roles before saving
            foreach (var roleId in requestedRoleIds)
            {
                bool exists = await _repo.RoleExistsAsync(roleId);

                if (!exists)
                    throw new KeyNotFoundException(
                        $"Role {roleId} does not exist.");
            }

            // Find roles the user doesn't already have
            var existingRoleIds = user.UserRoles
                .Select(ur => ur.RoleId)
                .ToHashSet();

            var newRoleIds = requestedRoleIds
                .Where(id => !existingRoleIds.Contains(id))
                .ToList();

            if (newRoleIds.Count == 0)
                return false;

            // Create new role assignments
            foreach (var roleId in newRoleIds)
            {
                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = roleId,
                    AssignedAt = DateTime.UtcNow
                };

                await _repo.AddUserRoleAsync(userRole);
            }

            // Save all assignments together
            await _repo.SaveChangesAsync();

            return true;
        }
    }
}
