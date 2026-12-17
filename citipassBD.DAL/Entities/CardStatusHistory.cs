using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("CardStatusHistory", Schema = "Card")]
    public class CardStatusHistory
    {
        [Key]
        public long Id { get; set; }

        public long CardId { get; set; }

        public CardStatus? PreviousStatus { get; set; }

        public CardStatus NewStatus { get; set; }

        public long? ChangedBy { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public DateTime ChangedAt { get; set; }

        [ForeignKey(nameof(CardId))]
        public Card Card { get; set; } = null!;

        [ForeignKey(nameof(ChangedBy))]
        public User? ChangedByUser { get; set; }
    }
}

