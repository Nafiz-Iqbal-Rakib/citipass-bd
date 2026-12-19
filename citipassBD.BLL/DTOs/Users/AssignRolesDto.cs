using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace citipassBD.DTOs.Users
{
    public class AssignRolesDto
    {
        [Required]
        [MinLength(1)]
        public List<long> RoleIds { get; set; } = new();
    }
}