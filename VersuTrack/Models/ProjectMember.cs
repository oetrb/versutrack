using System.ComponentModel.DataAnnotations;
using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class ProjectMember : BaseEntity
    {
        public int ProjectMemberId { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [MaxLength(50)]
        public ProjectMemberRole RoleInProject { get; set; }
    }
}
