using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("ApplicationReviews", Schema = "Registration")]
    public class ApplicationReview
    {
        [Key]
        public long Id { get; set; }

        public long ApplicationId { get; set; }

        public long ReviewerUserId { get; set; }

        public ReviewStatus ReviewStatus { get; set; }

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public DateTime ReviewedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public CitizenApplication Application { get; set; } = null!;

        [ForeignKey(nameof(ReviewerUserId))]
        public User ReviewerUser { get; set; } = null!;
    }
}

