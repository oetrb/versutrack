using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Euthanasia : BaseEntity
    {
        public int EuthanasiaId { get; set; }
        public DateTime Date {  get; set; }
        [MaxLength(100)]
        public string? Method { get; set; }
        public string? Reason { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
    }
}
