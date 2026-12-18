using citipassBD.BLL.Services.Interfaces;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;

namespace citipassBD.BLL.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        // Get user by ID
        public async Task<User?> GetUserByIdAsync(long userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.");
            }

            return await _repo.GetByIdAsync(userId);
        }

        // Get all users
        public async Task<IReadOnlyList<User>> GetAllUsersAsync()
        {
            return await _repo.GetAllAsync();
        }

        // Update user status
        public async Task<bool> UpdateUserStatusAsync(
            long userId,
            UserStatus status)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(
                    "Invalid user ID.");
            }

            var user = await _repo.GetByIdAsync(userId);

            if (user == null)
            {
                return false;
            }

            user.Status = status;
            user.UpdatedAt = DateTime.UtcNow;

            _repo.Update(user);

            await _repo.SaveChangesAsync();

            return true;
        }
    }
}