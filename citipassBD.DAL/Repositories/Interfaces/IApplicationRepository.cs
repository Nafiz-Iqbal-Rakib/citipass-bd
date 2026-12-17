using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface IApplicationRepository : IRepository<CitizenApplication>
    {
        Task<CitizenApplication?> GetByApplicationNumberAsync(string applicationNumber, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<CitizenApplication>> GetByStatusAsync(ApplicationStatus status, CancellationToken cancellationToken = default);
        Task<CitizenApplication?> GetWithDetailsAsync(long applicationId, CancellationToken cancellationToken = default);
    }
}

