using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;
using citipassBD.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class CardRepository : Repository<Card>, ICardRepository
    {
        public CardRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Card?> GetByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Credentials)
                .FirstOrDefaultAsync(c => c.CardNumber == cardNumber, cancellationToken);
        }

        public async Task<Card?> GetActiveCardByTypeAsync(long citizenId, CardType cardType, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(c => c.Credentials)
                .FirstOrDefaultAsync(c => c.CitizenId == citizenId && c.CardType == cardType && c.Status == CardStatus.Active, cancellationToken);
        }

        public async Task<IReadOnlyList<Card>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .AsNoTracking()
                .Where(c => c.CitizenId == citizenId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<CardCredential?> GetCredentialByIdentifierAsync(string credentialIdentifier, CancellationToken cancellationToken = default)
        {
            return await _context.CardCredentials
                .Include(cc => cc.Card)
                .FirstOrDefaultAsync(cc => cc.CredentialIdentifier == credentialIdentifier, cancellationToken);
        }
    }
}

