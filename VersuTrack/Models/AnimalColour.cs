using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class AnimalColour : BaseEntity
    {
        public int AnimalColourId { get; set; }
        [MaxLength(50)]
        public string Part { get; set; } = string.Empty;        //fur, feathers, ...
        [MaxLength(50)]
        public string Colour { get; set; } = string.Empty;

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
    }
}
