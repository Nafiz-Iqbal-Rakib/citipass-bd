using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class SecurityEventConfiguration : IEntityTypeConfiguration<SecurityEvent>
    {
        public void Configure(EntityTypeBuilder<SecurityEvent> builder)
        {
            builder.ToTable("SecurityEvents", "Audit", t =>
                t.HasCheckConstraint(
                    "CK_SecurityEvents_SingleSubject",
                    "NOT ([UserId] IS NOT NULL AND [CitizenId] IS NOT NULL)"));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EventType).HasConversion<string>().HasMaxLength(100).IsRequired();
            builder.Property(x => x.Severity).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.IpAddress).HasMaxLength(64);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.ResolvedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.User)
                .WithMany(u => u.SecurityEvents)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.SecurityEvents)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ResolvedByUser)
                .WithMany(u => u.ResolvedSecurityEvents)
                .HasForeignKey(x => x.ResolvedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.Severity);
            builder.HasIndex(x => x.EventType);
            builder.HasIndex(x => x.IsResolved);
            builder.HasIndex(x => x.CreatedAt);
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.CitizenId);
        }
    }
}

