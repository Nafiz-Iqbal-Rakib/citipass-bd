
namespace citipassBD.DTOs.Authentication
{
    public class CitizenAuthResponseDto
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? CitiPassNumber { get; set; }

        public TokenResponseDto? Tokens { get; set; }
    }
}
