using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Authentication
{
    public class CitizenOtpRequestDto
    {
        [Required]
        public string CitiPassNumber { get; set; } = string.Empty;
    }
}