using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class ProjectAnimal : BaseEntity
    {
        public int ProjectAnimalId { get; set; }

        public int ProjectId { get; set; }
        public Project? Project { get; set; }

        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public ProjectRole RoleInProject { get; set; }
    }
}
