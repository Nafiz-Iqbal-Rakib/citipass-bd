using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CitizenGovernmentIdentityConfiguration : IEntityTypeConfiguration<CitizenGovernmentIdentity>
    {
        public void Configure(EntityTypeBuilder<CitizenGovernmentIdentity> builder)
        {
            builder.ToTable("CitizenGovernmentIdentities", "Identity");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdentityType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.IdentifierEncrypted).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.IdentifierHash).HasMaxLength(256).IsRequired();
            builder.Property(x => x.IssuingAuthority).HasMaxLength(200);
            builder.Property(x => x.VerifiedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.GovernmentIdentities)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.CitizenId, x.IdentityType }).IsUnique();
            builder.HasIndex(x => new { x.IdentityType, x.IdentifierHash }).IsUnique();
            builder.HasIndex(x => x.CitizenId);
        }
    }
}

