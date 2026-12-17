using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("Users", Schema = "Auth")]
    public class User
    {
        [Key]
        public long Id { get; set; }

        public long? CitizenId { get; set; }

        public long? OrganizationId { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(254)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [Required]
        [MaxLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        public UserStatus Status { get; set; }

        public bool IsEmailVerified { get; set; }

        public bool IsMfaEnabled { get; set; }

        public DateTime? LastLoginAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen? Citizen { get; set; }

        [ForeignKey(nameof(OrganizationId))]
        [InverseProperty(nameof(Entities.Organization.Users))]
        public Organization? Organization { get; set; }

        [InverseProperty(nameof(UserRole.User))]
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        [InverseProperty(nameof(UserRole.AssignedByUser))]
        public ICollection<UserRole> AssignedUserRoles { get; set; } = new List<UserRole>();

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<ApplicationDocument> UploadedDocuments { get; set; } = new List<ApplicationDocument>();
        public ICollection<ApplicationReview> ApplicationReviews { get; set; } = new List<ApplicationReview>();
        [InverseProperty(nameof(Entities.Organization.ApprovedByUser))]
        public ICollection<Organization> ApprovedOrganizations { get; set; } = new List<Organization>();
        public ICollection<CardStatusHistory> CardStatusChanges { get; set; } = new List<CardStatusHistory>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<AuthenticationEvent> AuthenticationEvents { get; set; } = new List<AuthenticationEvent>();

        [InverseProperty(nameof(SecurityEvent.User))]
        public ICollection<SecurityEvent> SecurityEvents { get; set; } = new List<SecurityEvent>();

        [InverseProperty(nameof(SecurityEvent.ResolvedByUser))]
        public ICollection<SecurityEvent> ResolvedSecurityEvents { get; set; } = new List<SecurityEvent>();

        public ICollection<SystemSetting> UpdatedSystemSettings { get; set; } = new List<SystemSetting>();
    }
}

