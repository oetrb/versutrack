using VersuTrack.Models.Enums;

namespace VersuTrack.Models.Requests
{
    public class MultipleTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TaskPriority Priority { get; set; }
        public List<int> AnimalIds { get; set; } = new();
        public int? RoomId { get; set; }
        public int FacilityId { get; set; }
    }
}
