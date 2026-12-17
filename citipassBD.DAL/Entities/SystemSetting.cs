using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using citipassBD.DAL.Enums;

namespace citipassBD.DAL.Entities
{
    [Table("SystemSettings", Schema = "System")]
    public class SystemSetting
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string SettingKey { get; set; } = string.Empty;

        public string? SettingValue { get; set; }

        public SettingDataType DataType { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsEncrypted { get; set; }

        public long? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey(nameof(UpdatedBy))]
        public User? UpdatedByUser { get; set; }
    }
}

