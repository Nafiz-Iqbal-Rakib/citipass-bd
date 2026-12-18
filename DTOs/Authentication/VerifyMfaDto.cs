using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Authentication
{
    public class VerifyMfaDto
    {
        [Required]
        public string VerificationCode { get; set; } = string.Empty;
    }
}