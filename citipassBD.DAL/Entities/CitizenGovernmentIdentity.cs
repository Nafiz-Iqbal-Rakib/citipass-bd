using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("CitizenGovernmentIdentities", Schema = "Identity")]
    public class CitizenGovernmentIdentity
    {
        [Key]
        public long Id { get; set; }

        public long CitizenId { get; set; }

        public GovernmentIdentityType IdentityType { get; set; }

        [Required]
        [MaxLength(1000)]
        public string IdentifierEncrypted { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string IdentifierHash { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? IssuingAuthority { get; set; }

        public bool IsVerified { get; set; }

        public DateTime? VerifiedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen Citizen { get; set; } = null!;
    }
}

