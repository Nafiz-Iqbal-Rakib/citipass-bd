using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("ApplicationDocuments", Schema = "Registration")]
    public class ApplicationDocument
    {
        [Key]
        public long Id { get; set; }

        public long ApplicationId { get; set; }

        public DocumentType DocumentType { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string StorageKey { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? ContentType { get; set; }

        public long FileSize { get; set; }

        [MaxLength(256)]
        public string? FileHash { get; set; }

        public DateTime UploadedAt { get; set; }

        public long? UploadedBy { get; set; }

        [ForeignKey(nameof(ApplicationId))]
        public CitizenApplication Application { get; set; } = null!;

        [ForeignKey(nameof(UploadedBy))]
        public User? UploadedByUser { get; set; }
    }
}

