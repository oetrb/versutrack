using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class ResearchGroup : BaseEntity
    {
        public int ResearchGroupId { get; set; }
        [MaxLength(100)]
        public string GroupName { get; set; } = string.Empty;

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
