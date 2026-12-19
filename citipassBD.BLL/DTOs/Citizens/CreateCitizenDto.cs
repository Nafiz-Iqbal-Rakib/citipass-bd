using System.ComponentModel.DataAnnotations;
using citipassBD.DAL.Enums;

namespace citipassBD.BLL.DTOs.Citizens
{
    public class CreateCitizenDto
    {
        [Required]
        [MaxLength(50)]
        public string CitiPassNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }

        public Gender? Gender { get; set; }

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(254)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? PresentAddress { get; set; }

        [MaxLength(500)]
        public string? PermanentAddress { get; set; }

        [MaxLength(1000)]
        public string? ProfilePhotoUrl { get; set; }
    }
}
