using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens", "Auth");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash).HasMaxLength(256).IsRequired();
            builder.Property(x => x.ExpiresAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.RevokedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.CreatedByIp).HasMaxLength(64);
            builder.Property(x => x.RevokedByIp).HasMaxLength(64);

            builder.HasOne(x => x.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ReplacedByToken)
                .WithMany(t => t.ReplacedTokens)
                .HasForeignKey(x => x.ReplacedByTokenId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.TokenHash).IsUnique();
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.ExpiresAt);
            builder.HasIndex(x => x.ReplacedByTokenId);
        }
    }
}

