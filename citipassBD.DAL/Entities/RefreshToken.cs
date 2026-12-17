using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace citipassBD.DAL.Entities
{
    [Table("RefreshTokens", Schema = "Auth")]
    public class RefreshToken
    {
        [Key]
        public long Id { get; set; }

        public long UserId { get; set; }

        [Required]
        [MaxLength(256)]
        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public long? ReplacedByTokenId { get; set; }

        [MaxLength(64)]
        public string? CreatedByIp { get; set; }

        [MaxLength(64)]
        public string? RevokedByIp { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(ReplacedByTokenId))]
        public RefreshToken? ReplacedByToken { get; set; }

        [InverseProperty(nameof(ReplacedByToken))]
        public ICollection<RefreshToken> ReplacedTokens { get; set; } = new List<RefreshToken>();
    }
}

