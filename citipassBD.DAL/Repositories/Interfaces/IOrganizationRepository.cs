using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface IOrganizationRepository : IRepository<Organization>
    {
        Task<Organization?> GetByCodeAsync(string organizationCode, CancellationToken cancellationToken = default);
        Task<Organization?> GetByClientIdAsync(string clientId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Organization>> GetByStatusAsync(OrganizationStatus status, CancellationToken cancellationToken = default);
    }
}

