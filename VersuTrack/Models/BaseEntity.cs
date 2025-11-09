using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace VersuTrack.Models
{
    public abstract class BaseEntity
    {
        [JsonIgnore]          //hides in API responses
        public bool IsDeleted { get; set; } = false;


        //Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; } = "system";
        public DateTime? ModifiedAt { get; set; }
        public string? ModifiedBy { get; set; }

        // Concurrency token
        [Timestamp]
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
