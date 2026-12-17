using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface ILinkingRepository : IRepository<CitizenInstitutionLink>
    {
        Task<IReadOnlyList<CitizenInstitutionLink>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default);
        Task<CitizenInstitutionLink?> GetActiveOrPendingLinkAsync(long citizenId, long organizationId, LinkType linkType, CancellationToken cancellationToken = default);
    }
}

