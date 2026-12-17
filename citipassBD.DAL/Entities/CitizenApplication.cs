using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("CitizenApplications", Schema = "Registration")]
    public class CitizenApplication
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string ApplicationNumber { get; set; } = string.Empty;

        public long? CitizenId { get; set; }

        public ApplicationType ApplicationType { get; set; }

        [Required]
        [MaxLength(200)]
        public string ApplicantName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ApplicantPhone { get; set; } = string.Empty;

        [MaxLength(254)]
        public string? ApplicantEmail { get; set; }

        public string? ApplicationData { get; set; }

        public ApplicationStatus Status { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(CitizenId))]
        public Citizen? Citizen { get; set; }

        public ICollection<ApplicationDocument> Documents { get; set; } = new List<ApplicationDocument>();
        public ICollection<ApplicationReview> Reviews { get; set; } = new List<ApplicationReview>();
    }
}

