using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class OrganizationRepository : Repository<Organization>, IOrganizationRepository
    {
        public OrganizationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Organization?> GetByCodeAsync(string organizationCode, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(o => o.OrganizationCode == organizationCode, cancellationToken);
        }

        public async Task<Organization?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(o => o.ClientId == clientId, cancellationToken);
        }

        public async Task<IReadOnlyList<Organization>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(o => o.Status == status)
                .ToListAsync(cancellationToken);
        }
    }
}

