
namespace citipassBD.DTOs.Authentication
{
    public class MfaResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public TokenResponseDto? Tokens { get; set; }
    }
}
