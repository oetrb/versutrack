using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Strain : BaseEntity
    {
        public int StrainId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}
