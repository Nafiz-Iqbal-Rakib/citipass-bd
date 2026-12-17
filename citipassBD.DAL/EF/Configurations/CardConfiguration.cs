using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.ToTable("Cards", "Card");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CardNumber).HasMaxLength(50).IsRequired();
            builder.Property(x => x.CardType).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.IssuedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.ExpiresAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevokedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Citizen)
                .WithMany(c => c.Cards)
                .HasForeignKey(x => x.CitizenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.CardNumber).IsUnique();
            builder.HasIndex(x => new { x.CitizenId, x.CardType })
                .IsUnique()
                .HasFilter("[Status] = N'Active'");
            builder.HasIndex(x => x.CitizenId);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.CardType);
        }
    }
}

