using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("SecurityEvents", Schema = "Audit")]
    public class SecurityEvent
    {
        [Key]
        public long Id { get; set; }

        public long? UserId { get; set; }

        public long? CitizenId { get; set; }

        public SecurityEventType EventType { get; set; }

        public SecuritySeverity Severity { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(64)]
        public string? IpAddress { get; set; }

        [MaxLength(100)]
        public string? CorrelationId { get; set; }

        public bool IsResolved { get; set; }

        public DateTime? ResolvedAt { get; set; }

        public long? ResolvedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen? Citizen { get; set; }

        [ForeignKey(nameof(ResolvedBy))]
        public User? ResolvedByUser { get; set; }
    }
}

