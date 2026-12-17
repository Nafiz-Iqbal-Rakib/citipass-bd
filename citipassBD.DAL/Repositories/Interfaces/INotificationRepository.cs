using citipassBD.DAL.Entities;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IReadOnlyList<Notification>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Notification>> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DeviceToken>> GetActiveDeviceTokensForCitizenAsync(long citizenId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DeviceToken>> GetActiveDeviceTokensForUserAsync(long userId, CancellationToken cancellationToken = default);
    }
}

