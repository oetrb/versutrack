namespace VersuTrack.Models
{
    public class AnimalIdentifier : BaseEntity
    {
        public int AnimalIdentifierId { get; set; }

        public int AnimalId { get; set; }
        public Animal? Animal { get; set; }

        public string Type { get; set; } = string.Empty; // EarTag, Transponder, ...
        public string Value { get; set; } = string.Empty;

        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}
