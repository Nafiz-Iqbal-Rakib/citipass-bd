using citipassBD.DAL.Entities;

namespace citipassBD.DAL.Repositories.Interfaces
{
    public interface IAuditRepository
    {
        Task AddAuditLogAsync(AuditLog log, CancellationToken cancellationToken = default);
        Task AddAuthenticationEventAsync(AuthenticationEvent authEvent, CancellationToken cancellationToken = default);
        Task AddSecurityEventAsync(SecurityEvent securityEvent, CancellationToken cancellationToken = default);
        Task AddIntegrationLogAsync(IntegrationLog integrationLog, CancellationToken cancellationToken = default);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}

