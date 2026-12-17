using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
    {
        public void Configure(EntityTypeBuilder<DeviceToken> builder)
        {
            builder.ToTable("DeviceTokens", "Notification", t =>
                t.HasCheckConstraint(
                    "CK_DeviceTokens_Owner",
                    "([CitizenId] IS NOT NULL AND [UserId] IS NULL) OR ([CitizenId] IS NULL AND [UserId] IS NOT NULL)"));

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DeviceTokenEncrypted).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.TokenHash).HasMaxLength(256).IsRequired();
            builder.Property(x => x.DevicePlatform).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.LastUsedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevokedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.DeviceTokens)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.User)
                .WithMany(u => u.DeviceTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.TokenHash).IsUnique();
            builder.HasIndex(x => x.CitizenId);
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.IsActive);
        }
    }
}

