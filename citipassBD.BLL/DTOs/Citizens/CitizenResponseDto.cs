namespace citipassBD.BLL.DTOs.Citizens
{
    public class CitizenResponseDto
    {
        public long Id { get; set; }

        public string CitiPassNumber { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }

        public string? Gender { get; set; }

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? PresentAddress { get; set; }

        public string? PermanentAddress { get; set; }

        public string? ProfilePhotoUrl { get; set; }

        public string Status { get; set; } = string.Empty;

        public bool IsPhoneVerified { get; set; }

        public DateTime RegisteredAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
