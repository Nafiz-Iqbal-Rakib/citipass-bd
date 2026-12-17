using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
    {
        public void Configure(EntityTypeBuilder<SystemSetting> builder)
        {
            builder.ToTable("SystemSettings", "System");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SettingKey).HasMaxLength(150).IsRequired();
            builder.Property(x => x.DataType).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.UpdatedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.UpdatedByUser)
                .WithMany(u => u.UpdatedSystemSettings)
                .HasForeignKey(x => x.UpdatedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.SettingKey).IsUnique();
        }
    }
}

