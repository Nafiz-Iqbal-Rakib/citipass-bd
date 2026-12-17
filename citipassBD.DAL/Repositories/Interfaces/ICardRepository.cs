using citipassBD.DAL.Entities;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface ICardRepository : IRepository<Card>
    {
        Task<Card?> GetByCardNumberAsync(string cardNumber, CancellationToken cancellationToken = default);
        Task<Card?> GetActiveCardByTypeAsync(long citizenId, CardType cardType, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Card>> GetByCitizenIdAsync(long citizenId, CancellationToken cancellationToken = default);
        Task<CardCredential?> GetCredentialByIdentifierAsync(string credentialIdentifier, CancellationToken cancellationToken = default);
    }
}

