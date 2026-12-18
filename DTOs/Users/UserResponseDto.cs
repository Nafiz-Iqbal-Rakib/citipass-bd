
namespace citipassBD.DTOs.Users
{
    public class UserResponseDto
    {
        public long Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsEmailVerified { get; set; }

        public DateTime? LastLoginAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
