using citipassBD.DAL.Entities;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<User?> GetWithRolesAsync(long userId, CancellationToken cancellationToken = default);
        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
        Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
        Task<bool> RoleExistsAsync(long roleId,CancellationToken cancellationToken = default);

        Task AddUserRoleAsync(UserRole userRole,CancellationToken cancellationToken = default);
    }
}
