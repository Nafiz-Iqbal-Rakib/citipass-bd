using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class LinkingRepository : Repository<CitizenInstitutionLink>, ILinkingRepository
    {
        public LinkingRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<CitizenInstitutionLink>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(l => l.Organization)
                .Where(l => l.CitizenId == citizenId)
                .OrderByDescending(l => l.RequestedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<CitizenInstitutionLink?> GetActiveOrPendingLinkAsync(long citizenId, long organizationId, LinkType linkType, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(
                l => l.CitizenId == citizenId
                    && l.OrganizationId == organizationId
                    && l.LinkType == linkType
                    && (l.Status == LinkStatus.Pending || l.Status == LinkStatus.Active),
                cancellationToken);
        }
    }
}

