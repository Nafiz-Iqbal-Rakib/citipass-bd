using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class CitizenRepository : Repository<Citizen>, ICitizenRepository
    {
        public CitizenRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Citizen?> GetByCitiPassNumberAsync(string citiPassNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.CitiPassNumber == citiPassNumber, cancellationToken);
        }

        public async Task<IReadOnlyList<Citizen>> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.PhoneNumber == phoneNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<Citizen?> GetWithIdentitiesAsync(long citizenId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.GovernmentIdentities)
                .FirstOrDefaultAsync(c => c.Id == citizenId, cancellationToken);
        }
    }
}

