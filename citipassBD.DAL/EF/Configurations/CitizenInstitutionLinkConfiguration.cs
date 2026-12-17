using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CitizenInstitutionLinkConfiguration : IEntityTypeConfiguration<CitizenInstitutionLink>
    {
        public void Configure(EntityTypeBuilder<CitizenInstitutionLink> builder)
        {
            builder.ToTable("CitizenInstitutionLinks", "Linking");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LinkType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.RequestedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.VerifiedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.LinkedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevokedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevocationReason).HasMaxLength(500);

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.InstitutionLinks)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Organization)
                .WithMany(o => o.CitizenLinks)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.CitizenId, x.OrganizationId, x.LinkType })
                .IsUnique()
                .HasFilter("[Status] IN (N'Pending', N'Active')");
            builder.HasIndex(x => x.CitizenId);
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.Status);
        }
    }
}

