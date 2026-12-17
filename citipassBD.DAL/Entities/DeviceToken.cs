using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("DeviceTokens", Schema = "Notification")]
    public class DeviceToken
    {
        [Key]
        public long Id { get; set; }

        public long? CitizenId { get; set; }

        public long? UserId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string DeviceTokenEncrypted { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string TokenHash { get; set; } = string.Empty;

        public DevicePlatform DevicePlatform { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? LastUsedAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen? Citizen { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }
    }
}

