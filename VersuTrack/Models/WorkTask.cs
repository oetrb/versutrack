using System.ComponentModel.DataAnnotations;
using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class WorkTask : BaseEntity
    {
        public int WorkTaskId { get; set; }
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public bool IsCompleted { get; set; } = false;
        public DateTime? DateCompleted { get; set; }

        public int? AnimalId { get; set; }
        public Animal? Animal { get; set; }

        public int? RoomId { get; set; }
        public Room? Room { get; set; }

        public int FacilityId { get; set; }
        public Facility Facility { get; set; } = null!;
    }
}
