using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Location : BaseEntity
    {
        public int LocationId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(100)]
        public string? Country { get; set; }
        [MaxLength(100)]
        public string? City { get; set; }
        [MaxLength(20)]
        public string? PostalCode { get; set; }
        [MaxLength(100)]
        public string? Street { get; set; }
        [MaxLength(20)]
        public string? HouseNumber { get; set; }
        [MaxLength(255)]
        public string? Description { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
    }
}
