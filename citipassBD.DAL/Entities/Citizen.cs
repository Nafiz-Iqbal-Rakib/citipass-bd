using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("Citizens", Schema = "Identity")]
    public class Citizen
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string CitiPassNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateOnly? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(254)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? PresentAddress { get; set; }

        [MaxLength(500)]
        public string? PermanentAddress { get; set; }

        [MaxLength(1000)]
        public string? ProfilePhotoUrl { get; set; }

        public CitizenStatus Status { get; set; }

        public bool IsPhoneVerified { get; set; }

        public DateTime RegisteredAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public User? User { get; set; }

        public ICollection<CitizenGovernmentIdentity> GovernmentIdentities { get; set; } = new List<CitizenGovernmentIdentity>();
        public ICollection<CitizenApplication> Applications { get; set; } = new List<CitizenApplication>();
        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<CitizenInstitutionLink> InstitutionLinks { get; set; } = new List<CitizenInstitutionLink>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<AuthenticationEvent> AuthenticationEvents { get; set; } = new List<AuthenticationEvent>();
        public ICollection<SecurityEvent> SecurityEvents { get; set; } = new List<SecurityEvent>();
    }
}

