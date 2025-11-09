using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class User : BaseEntity
    {
        public int UserId { get; set; }

        // External ID from Shibboleth (e.g., ab123@fu-berlin.de)
        [MaxLength(200)]
        public string ExternalId { get; set; } = string.Empty;

        [MaxLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(50)]
        public string Role { get; set; } = "Guest"; // Default role

        public bool IsActive { get; set; } = true;

        //Location, Projects, Animals
    }
}
