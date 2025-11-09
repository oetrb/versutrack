using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class Document : BaseEntity
    {
        public int DocumentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DocumentType DocType { get; set; }
        public string Version {  get; set; } = "1.0";
        public string Hash {  get; set; } = string.Empty;    //checksum SHA-256
        public string RelativePath { get; set; } = null!;
        public string ContentType { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public string UploadedBy { get; set; } = string.Empty;
        public DateTime? RetentionUntil { get; set; }
        public string? ConfidentialityLevel { get; set; }

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? AnimalId { get; set; }
        public Animal? Animal { get; set; }

        public int? RoomId { get; set; }
        public Room? Room { get; set; }
    }
}
