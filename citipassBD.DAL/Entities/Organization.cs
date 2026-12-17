using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("Organizations", Schema = "Organization")]
    public class Organization
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrganizationCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        public OrganizationType OrganizationType { get; set; }

        [MaxLength(100)]
        public string? RegistrationNumber { get; set; }

        [MaxLength(150)]
        public string? ClientId { get; set; }

        [MaxLength(254)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public OrganizationStatus Status { get; set; }

        [MaxLength(1000)]
        public string? ApiBaseUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public long? ApprovedBy { get; set; }

        [ForeignKey(nameof(ApprovedBy))]
        [InverseProperty(nameof(User.ApprovedOrganizations))]
        public User? ApprovedByUser { get; set; }

        [InverseProperty(nameof(User.Organization))]
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<CitizenInstitutionLink> CitizenLinks { get; set; } = new List<CitizenInstitutionLink>();
        public ICollection<IntegrationLog> IntegrationLogs { get; set; } = new List<IntegrationLog>();
    }
}

