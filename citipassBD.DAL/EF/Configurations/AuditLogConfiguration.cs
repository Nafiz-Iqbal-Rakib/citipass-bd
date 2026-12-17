using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs", "Audit", t =>
                t.HasCheckConstraint(
                    "CK_AuditLogs_SingleActor",
                    "NOT ([ActorUserId] IS NOT NULL AND [ActorCitizenId] IS NOT NULL)"));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Action).HasMaxLength(100).IsRequired();
            builder.Property(x => x.EntityName).HasMaxLength(150);
            builder.Property(x => x.EntityId).HasMaxLength(100);
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.IpAddress).HasMaxLength(64);
            builder.Property(x => x.UserAgent).HasMaxLength(500);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.ActorUser)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(x => x.ActorUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ActorCitizen)
                .WithMany(c => c.AuditLogs)
                .HasForeignKey(x => x.ActorCitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.ActorUserId);
            builder.HasIndex(x => x.ActorCitizenId);
            builder.HasIndex(x => x.Action);
            builder.HasIndex(x => x.CreatedAt);
            builder.HasIndex(x => new { x.EntityName, x.EntityId });
        }
    }
}

