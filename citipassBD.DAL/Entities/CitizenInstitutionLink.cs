using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("CitizenInstitutionLinks", Schema = "Linking")]
    public class CitizenInstitutionLink
    {
        [Key]
        public long Id { get; set; }

        public long CitizenId { get; set; }

        public long OrganizationId { get; set; }

        public LinkType LinkType { get; set; }

        public LinkStatus Status { get; set; }

        public DateTime RequestedAt { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public DateTime? LinkedAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        [MaxLength(500)]
        public string? RevocationReason { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen Citizen { get; set; } = null!;

        [ForeignKey(nameof(OrganizationId))]
        public Organization Organization { get; set; } = null!;
    }
}

