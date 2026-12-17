using citipassBD.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace citipassBD.DAL.EF.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles", "Auth");

            builder.HasKey(x => new { x.UserId, x.RoleId });

            builder.Property(x => x.AssignedAt).HasColumnType("datetime2(0)");

            builder.HasOne(x => x.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AssignedByUser)
                .WithMany(u => u.AssignedUserRoles)
                .HasForeignKey(x => x.AssignedBy)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(x => x.RoleId);
            builder.HasIndex(x => x.AssignedBy);
        }
    }
}

