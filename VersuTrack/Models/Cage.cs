using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Cage : BaseEntity
    {
        public int CageId { get; set; }
        [MaxLength(100)]
        public string Type { get; set; } = string.Empty;
        public string? Comment { get; set; }

        public int? RoomId { get; set; }
        public Room? Room { get; set; }

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
        public ICollection<CageAssignment> Assignments { get; set; } = new List<CageAssignment>();
    }
}
