using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CardStatusHistoryConfiguration : IEntityTypeConfiguration<CardStatusHistory>
    {
        public void Configure(EntityTypeBuilder<CardStatusHistory> builder)
        {
            builder.ToTable("CardStatusHistory", "Card");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PreviousStatus).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.NewStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(500);
            builder.Property(x => x.ChangedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Card)
                .WithMany(c => c.StatusHistory)
                .HasForeignKey(x => x.CardId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ChangedByUser)
                .WithMany(u => u.CardStatusChanges)
                .HasForeignKey(x => x.ChangedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.CardId);
            builder.HasIndex(x => x.ChangedAt);
            builder.HasIndex(x => x.ChangedBy);
        }
    }
}

