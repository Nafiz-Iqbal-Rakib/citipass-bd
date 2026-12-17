using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class CardCredentialConfiguration : IEntityTypeConfiguration<CardCredential>
    {
        public void Configure(EntityTypeBuilder<CardCredential> builder)
        {
            builder.ToTable("CardCredentials", "Card");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CredentialType).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.CredentialIdentifier).HasMaxLength(100).IsRequired();
            builder.Property(x => x.CredentialHash).HasMaxLength(256).IsRequired();
            builder.Property(x => x.IssuedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.ExpiresAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevokedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();

            builder.HasOne(x => x.Card)
                .WithMany(c => c.Credentials)
                .HasForeignKey(x => x.CardId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.CredentialIdentifier).IsUnique();
            builder.HasIndex(x => x.CardId);
            builder.HasIndex(x => x.Status);
        }
    }
}

