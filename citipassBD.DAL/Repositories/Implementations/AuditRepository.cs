using citipassBD.DAL.EF;
using citipassBD.DAL.Entities;
using citipassBD.DAL.Repositories.Interfaces;

namespace citipassBD.DAL.Repositories.Implementations
{
    public class AuditRepository : IAuditRepository
    {
        private readonly AppDbContext _context;

        public AuditRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAuditLogAsync(AuditLog log, CancellationToken cancellationToken = default)
        {
            await _context.AuditLogs.AddAsync(log, cancellationToken);
        }

        public async Task AddAuthenticationEventAsync(AuthenticationEvent authEvent, CancellationToken cancellationToken = default)
        {
            await _context.AuthenticationEvents.AddAsync(authEvent, cancellationToken);
        }

        public async Task AddSecurityEventAsync(SecurityEvent securityEvent, CancellationToken cancellationToken = default)
        {
            await _context.SecurityEvents.AddAsync(securityEvent, cancellationToken);
        }

        public async Task AddIntegrationLogAsync(IntegrationLog integrationLog, CancellationToken cancellationToken = default)
        {
            await _context.IntegrationLogs.AddAsync(integrationLog, cancellationToken);
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

