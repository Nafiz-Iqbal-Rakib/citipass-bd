using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class ApplicationReviewConfiguration : IEntityTypeConfiguration<ApplicationReview>
    {
        public void Configure(EntityTypeBuilder<ApplicationReview> builder)
        {
            builder.ToTable("ApplicationReviews", "Registration");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Remarks).HasMaxLength(1000);
            builder.Property(x => x.ReviewedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Application)
                .WithMany(a => a.Reviews)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ReviewerUser)
                .WithMany(u => u.ApplicationReviews)
                .HasForeignKey(x => x.ReviewerUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.ApplicationId);
            builder.HasIndex(x => x.ReviewerUserId);
            builder.HasIndex(x => x.ReviewedAt);
        }
    }
}

