using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Authentication
{
    public class LogoutDto
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}