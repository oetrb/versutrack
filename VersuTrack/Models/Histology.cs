using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Histology : BaseEntity
    {
        public int HistologyId { get; set; }
        public DateTime FindingDate { get; set; }
        [MaxLength(50)]
        public string? VNumber { get; set; }
        [MaxLength(50)]
        public string? Type { get; set; }
        public string? Diagnosis { get; set; }
        public string? Report {  get; set; }
        public string? Comment { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
    }
}
