using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace citipassBD.DAL.Entities
{
    [Table("UserRoles", Schema = "Auth")]
    [PrimaryKey(nameof(UserId), nameof(RoleId))]
    public class UserRole
    {
        public long UserId { get; set; }

        public long RoleId { get; set; }

        public DateTime AssignedAt { get; set; }

        public long? AssignedBy { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(RoleId))]
        public Role Role { get; set; } = null!;

        [ForeignKey(nameof(AssignedBy))]
        public User? AssignedByUser { get; set; }
    }
}

