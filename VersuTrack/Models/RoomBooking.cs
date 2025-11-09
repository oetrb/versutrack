using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class RoomBooking : BaseEntity
    {
        public int RoomBookingId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        [MaxLength(200)]
        public string Purpose { get; set; } = string.Empty;

        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
