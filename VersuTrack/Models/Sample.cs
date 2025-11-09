using System.ComponentModel.DataAnnotations;
using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class Sample : BaseEntity
    {
        public int SampleId { get; set; }
        public DateTime CollectionDate { get; set; }
        [MaxLength(50)]
        public SampleType Type { get; set; }
        public string Result { get; set; } = string.Empty;
        public string? Comment { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;

        public int StorageLocation {  get; set; }
        public Location Location { get; set; } = null!;
    }
}
