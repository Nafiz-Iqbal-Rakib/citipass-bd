using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Authentication
{
    public class RefreshTokenDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}