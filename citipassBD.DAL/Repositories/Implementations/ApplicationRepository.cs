using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class ApplicationRepository : Repository<CitizenApplication>, IApplicationRepository
    {
        public ApplicationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<CitizenApplication?> GetByApplicationNumberAsync(string applicationNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.ApplicationNumber == applicationNumber, cancellationToken);
        }

        public async Task<IReadOnlyList<CitizenApplication>> GetByStatusAsync(ApplicationStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(a => a.Status == status)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<CitizenApplication?> GetWithDetailsAsync(long applicationId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(a => a.Documents)
                .Include(a => a.Reviews)
                .FirstOrDefaultAsync(a => a.Id == applicationId, cancellationToken);
        }
    }
}

