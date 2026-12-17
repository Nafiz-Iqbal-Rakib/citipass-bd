using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("CardCredentials", Schema = "Card")]
    public class CardCredential
    {
        [Key]
        public long Id { get; set; }

        public long CardId { get; set; }

        public CredentialType CredentialType { get; set; }

        [Required]
        [MaxLength(100)]
        public string CredentialIdentifier { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string CredentialHash { get; set; } = string.Empty;

        public DateTime IssuedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public CredentialStatus Status { get; set; }

        [ForeignKey(nameof(CardId))]
        public Card Card { get; set; } = null!;
    }
}

