using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Room : BaseEntity
    {
        public int RoomId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public int? LocationId { get; set; }
        public Location? Location { get; set; }

        public ICollection<Cage> Cages { get; set; } = new List<Cage>();
        public ICollection<RoomBooking> Bookings { get; set; } = new List<RoomBooking>();
        public ICollection<WorkTask> WorkTasks { get; set; } = new List<WorkTask>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
