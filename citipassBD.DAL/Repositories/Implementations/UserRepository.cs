using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }

        public async Task<User?> GetWithRolesAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        }

        public async Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        {
            return await _context.RefreshTokens.Include(rt => rt.User).FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);
        }

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        }
        // Check whether a role exists
        public async Task<bool> RoleExistsAsync(long roleId,CancellationToken cancellationToken = default)
        {
            return await _context.Set<Role>().AnyAsync(r => r.Id == roleId, cancellationToken);
        }

        // Add a user-role relationship
        public async Task AddUserRoleAsync(UserRole userRole,CancellationToken cancellationToken = default)
        {
            await _context.Set<UserRole>().AddAsync(userRole, cancellationToken);
        }                                                                                                                                                                                                                                                                                                                                                                                                                              
    }
}
