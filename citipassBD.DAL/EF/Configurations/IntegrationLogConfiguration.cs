using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class IntegrationLogConfiguration : IEntityTypeConfiguration<IntegrationLog>
    {
        public void Configure(EntityTypeBuilder<IntegrationLog> builder)
        {
            builder.ToTable("IntegrationLogs", "Integration");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.IntegrationType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.Endpoint).HasMaxLength(1000);
            builder.Property(x => x.HttpMethod).HasMaxLength(10);
            builder.Property(x => x.RequestTimestamp).HasColumnType("datetime2(0)");
            builder.Property(x => x.ResponseTimestamp).HasColumnType("datetime2(0)");
            builder.Property(x => x.ErrorCode).HasMaxLength(100);
            builder.Property(x => x.ErrorMessage).HasMaxLength(2000);

            builder.HasOne(x => x.Organization)
                .WithMany(o => o.IntegrationLogs)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.CorrelationId);
            builder.HasIndex(x => x.RequestTimestamp);
            builder.HasIndex(x => x.IsSuccessful);
        }
    }
}

