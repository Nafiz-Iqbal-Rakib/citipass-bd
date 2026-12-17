using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class SystemRepository : ISystemRepository
    {
        private readonly AppDbContext _context;

        public SystemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SystemSetting?> GetSettingByKeyAsync(string settingKey, CancellationToken cancellationToken = default)
        {
            return await _context.SystemSettings
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SettingKey == settingKey, cancellationToken);
        }

        public async Task<IReadOnlyList<ReferenceData>> GetReferenceDataByCategoryAsync(string category, bool activeOnly = true, CancellationToken cancellationToken = default)
        {
            var query = _context.ReferenceData
                .AsNoTracking()
                .Where(r => r.Category == category);

            if (activeOnly)
            {
                query = query.Where(r => r.IsActive);
            }

            return await query
                .OrderBy(r => r.SortOrder)
                .ToListAsync(cancellationToken);
        }

        public async Task<ReferenceData?> GetReferenceDataAsync(string category, string code, CancellationToken cancellationToken = default)
        {
            return await _context.ReferenceData
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Category == category && r.Code == code, cancellationToken);
        }
    }
}

