using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<Notification>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(n => n.CitizenId == citizenId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Notification>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<DeviceToken>> GetActiveDeviceTokensForCitizenAsync(long citizenId, CancellationToken cancellationToken = default)
        {
            return await _context.DeviceTokens
                .AsNoTracking()
                .Where(dt => dt.CitizenId == citizenId && dt.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<DeviceToken>> GetActiveDeviceTokensForUserAsync(long userId, CancellationToken cancellationToken = default)
        {
            return await _context.DeviceTokens
                .AsNoTracking()
                .Where(dt => dt.UserId == userId && dt.IsActive)
                .ToListAsync(cancellationToken);
        }
    }
}

