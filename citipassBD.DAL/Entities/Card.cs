using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("Cards", Schema = "Card")]
    public class Card
    {
        [Key]
        public long Id { get; set; }

        public long CitizenId { get; set; }

        [Required]
        [MaxLength(50)]
        public string CardNumber { get; set; } = string.Empty;

        public CardType CardType { get; set; }

        public CardStatus Status { get; set; }

        public DateTime? IssuedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen Citizen { get; set; } = null!;

        public ICollection<CardCredential> Credentials { get; set; } = new List<CardCredential>();
        public ICollection<CardStatusHistory> StatusHistory { get; set; } = new List<CardStatusHistory>();
    }
}

