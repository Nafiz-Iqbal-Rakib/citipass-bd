using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class NotificationDeliveryConfiguration : IEntityTypeConfiguration<NotificationDelivery>
    {
        public void Configure(EntityTypeBuilder<NotificationDelivery> builder)
        {
            builder.ToTable("NotificationDeliveries", "Notification");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Channel).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Recipient).HasMaxLength(254).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.ProviderMessageId).HasMaxLength(200);
            builder.Property(x => x.SentAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.FailedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.ErrorMessage).HasMaxLength(1000);
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Notification)
                .WithMany(n => n.Deliveries)
                .HasForeignKey(x => x.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.NotificationId);
            builder.HasIndex(x => x.Status);
        }
    }
}

