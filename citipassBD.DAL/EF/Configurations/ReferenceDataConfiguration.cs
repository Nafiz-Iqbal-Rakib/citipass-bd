using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class ReferenceDataConfiguration : IEntityTypeConfiguration<ReferenceData>
    {
        public void Configure(EntityTypeBuilder<ReferenceData> builder)
        {
            builder.ToTable("ReferenceData", "System");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Category).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(100).IsRequired();
            builder.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.CreatedAt).HasColumnType("datetime2(0)");
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.Parent)
                .WithMany(p => p.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => new { x.Category, x.Code }).IsUnique();
            builder.HasIndex(x => x.Category);
            builder.HasIndex(x => x.ParentId);
            builder.HasIndex(x => x.IsActive);
        }
    }
}

