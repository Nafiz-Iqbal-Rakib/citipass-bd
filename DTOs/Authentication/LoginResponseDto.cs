
namespace citipassBD.DTOs.Authentication
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public long? UserId { get; set; }

        public string? Email { get; set; }

        public TokenResponseDto? Tokens { get; set; }

        public bool RequiresMfa { get; set; }
    }
}
