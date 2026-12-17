using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CitizenConfiguration : IEntityTypeConfiguration<Citizen>
    {
        public void Configure(EntityTypeBuilder<Citizen> builder)
        {
            builder.ToTable("Citizens", "Identity");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CitiPassNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.DateOfBirth).HasColumnType("date");
            builder.Property(x => x.Gender).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.PhoneNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Email).HasMaxLength(254);
            builder.Property(x => x.PresentAddress).HasMaxLength(500);
            builder.Property(x => x.PermanentAddress).HasMaxLength(500);
            builder.Property(x => x.ProfilePhotoUrl).HasMaxLength(1000);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.RegisteredAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasIndex(x => x.CitiPassNumber).IsUnique();
            builder.HasIndex(x => x.PhoneNumber);
            builder.HasIndex(x => x.Email);
        }
    }
}

