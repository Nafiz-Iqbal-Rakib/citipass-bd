using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("NotificationDeliveries", Schema = "Notification")]
    public class NotificationDelivery
    {
        [Key]
        public long Id { get; set; }

        public long NotificationId { get; set; }

        public NotificationChannel Channel { get; set; }

        [Required]
        [MaxLength(254)]
        public string Recipient { get; set; } = string.Empty;

        public DeliveryStatus Status { get; set; }

        [MaxLength(200)]
        public string? ProviderMessageId { get; set; }

        public int AttemptCount { get; set; }

        public DateTime? SentAt { get; set; }

        public DateTime? FailedAt { get; set; }

        [MaxLength(1000)]
        public string? ErrorMessage { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(NotificationId))]
        public Notification Notification { get; set; } = null!;
    }
}

