using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Authentication
{
    public class CitizenOtpVerifyDto
    {
        [Required]
        public string CitiPassNumber { get; set; } = string.Empty;

        [Required]
        public string Otp { get; set; } = string.Empty;
    }
}