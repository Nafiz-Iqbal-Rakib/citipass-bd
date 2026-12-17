using citipassBD.DAL.Entities;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface ICitizenRepository : IRepository<Citizen>
    {
        Task<Citizen?> GetByCitiPassNumberAsync(string citiPassNumber, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Citizen>> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<Citizen?> GetWithIdentitiesAsync(long citizenId, CancellationToken cancellationToken = default);
    }
}

