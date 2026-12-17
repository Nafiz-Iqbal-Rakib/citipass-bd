using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace citipassBD.DAL.Entities
{
    [Table("AuditLogs", Schema = "Audit")]
    public class AuditLog
    {
        [Key]
        public long Id { get; set; }

        public long? ActorUserId { get; set; }

        public long? ActorCitizenId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? EntityName { get; set; }

        [MaxLength(100)]
        public string? EntityId { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(64)]
        public string? IpAddress { get; set; }

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        [MaxLength(100)]
        public string? CorrelationId { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(ActorUserId))]
        public User? ActorUser { get; set; }

        [ForeignKey(nameof(ActorCitizenId))]
        public Citizen? ActorCitizen { get; set; }
    }
}

