using citipassBD.DAL.Entities;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface ISystemRepository
    {
        Task<SystemSetting?> GetSettingByKeyAsync(string settingKey, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ReferenceData>> GetReferenceDataByCategoryAsync(string category, bool activeOnly = true, CancellationToken cancellationToken = default);
        Task<ReferenceData?> GetReferenceDataAsync(string category, string code, CancellationToken cancellationToken = default);
    }
}

