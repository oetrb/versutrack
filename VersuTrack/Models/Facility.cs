using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Facility : BaseEntity
    {
        public int FacilityId { get; set; }
        [MaxLength(100)]
        public string FacilityName { get; set; } = string.Empty;

        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<WorkTask> WorkTasks { get; set; } = new List<WorkTask>();
    }
}
