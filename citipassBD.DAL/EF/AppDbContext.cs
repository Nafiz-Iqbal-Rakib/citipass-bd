using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace citipassBD.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Citizen> Citizens { get; set; }
        public DbSet<CitizenGovernmentIdentity> CitizenGovernmentIdentities { get; set; }
        public DbSet<CitizenApplication> CitizenApplications { get; set; }
        public DbSet<ApplicationDocument> ApplicationDocuments { get; set; }
        public DbSet<ApplicationReview> ApplicationReviews { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardCredential> CardCredentials { get; set; }
        public DbSet<CardStatusHistory> CardStatusHistory { get; set; }
        public DbSet<CitizenInstitutionLink> CitizenInstitutionLinks { get; set; }
        public DbSet<IntegrationLog> IntegrationLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationDelivery> NotificationDeliveries { get; set; }
        public DbSet<DeviceToken> DeviceTokens { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<AuthenticationEvent> AuthenticationEvents { get; set; }
        public DbSet<SecurityEvent> SecurityEvents { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<ReferenceData> ReferenceData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
