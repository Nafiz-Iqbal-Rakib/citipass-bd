using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Users
{
    public class UpdateUserRequestDto
    {
        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        public string? PhoneNumber { get; set; }
    }
}