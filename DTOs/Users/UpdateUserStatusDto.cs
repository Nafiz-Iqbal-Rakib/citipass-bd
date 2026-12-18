using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Users
{
    public class UpdateUserStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}