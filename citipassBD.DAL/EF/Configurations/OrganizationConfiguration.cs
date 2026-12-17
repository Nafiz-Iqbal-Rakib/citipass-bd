using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable("Organizations", "Organization");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrganizationCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(250).IsRequired();
            builder.Property(x => x.OrganizationType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.RegistrationNumber).HasMaxLength(100);
            builder.Property(x => x.ClientId).HasMaxLength(150);
            builder.Property(x => x.Email).HasMaxLength(254);
            builder.Property(x => x.PhoneNumber).HasMaxLength(20);
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.ApiBaseUrl).HasMaxLength(1000);
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.ApprovedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.ApprovedByUser)
                .WithMany(u => u.ApprovedOrganizations)
                .HasForeignKey(x => x.ApprovedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.OrganizationCode).IsUnique();
            builder.HasIndex(x => x.ClientId)
                .IsUnique()
                .HasFilter("[ClientId] IS NOT NULL");
            builder.HasIndex(x => x.OrganizationType);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.ApprovedBy);
        }
    }
}

