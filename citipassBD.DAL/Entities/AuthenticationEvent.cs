using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("AuthenticationEvents", Schema = "Audit")]
    public class AuthenticationEvent
    {
        [Key]
        public long Id { get; set; }

        public long? UserId { get; set; }

        public long? CitizenId { get; set; }

        public AuthenticationMethod AuthenticationMethod { get; set; }

        public AuthEventType EventType { get; set; }

        public bool IsSuccessful { get; set; }

        [MaxLength(64)]
        public string? IpAddress { get; set; }

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        [MaxLength(500)]
        public string? FailureReason { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen? Citizen { get; set; }
    }
}

