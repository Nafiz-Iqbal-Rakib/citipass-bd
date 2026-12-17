using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CitizenApplicationConfiguration : IEntityTypeConfiguration<CitizenApplication>
    {
        public void Configure(EntityTypeBuilder<CitizenApplication> builder)
        {
            builder.ToTable("CitizenApplications", "Registration");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ApplicationNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.ApplicationType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.ApplicantName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.ApplicantPhone).HasMaxLength(20).IsRequired();
            builder.Property(x => x.ApplicantEmail).HasMaxLength(254);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.SubmittedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.Applications)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.ApplicationNumber).IsUnique();
            builder.HasIndex(x => x.CitizenId);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.ApplicationType);
            builder.HasIndex(x => x.SubmittedAt);
        }
    }
}

