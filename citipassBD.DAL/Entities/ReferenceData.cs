using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace citipassBD.DAL.Entities
{
    [Table("ReferenceData", Schema = "System")]
    public class ReferenceData
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public long? ParentId { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(ParentId))]
        public ReferenceData? Parent { get; set; }

        [InverseProperty(nameof(Parent))]
        public ICollection<ReferenceData> Children { get; set; } = new List<ReferenceData>();
    }
}

