using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class AuthenticationEventConfiguration : IEntityTypeConfiguration<AuthenticationEvent>
    {
        public void Configure(EntityTypeBuilder<AuthenticationEvent> builder)
        {
            builder.ToTable("AuthenticationEvents", "Audit", t =>
                t.HasCheckConstraint(
                    "CK_AuthenticationEvents_SingleSubject",
                    "NOT ([UserId] IS NOT NULL AND [CitizenId] IS NOT NULL)"));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AuthenticationMethod).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.EventType).HasConversion<string>().HasMaxLength(50).IsRequired();
            builder.Property(x => x.IpAddress).HasMaxLength(64);
            builder.Property(x => x.UserAgent).HasMaxLength(500);
            builder.Property(x => x.FailureReason).HasMaxLength(500);
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.User)
                .WithMany(u => u.AuthenticationEvents)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.AuthenticationEvents)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.CitizenId);
            builder.HasIndex(x => x.CreatedAt);
            builder.HasIndex(x => x.IsSuccessful);
        }
    }
}

