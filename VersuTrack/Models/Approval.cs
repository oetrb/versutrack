using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Approval : BaseEntity
    {
        public int ApprovalId { get; set; }
        [MaxLength(100)]
        public string ApprovalNumber { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? ProjectLeader { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? LocationId { get; set; }
        public Location? Location { get; set; }

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}
