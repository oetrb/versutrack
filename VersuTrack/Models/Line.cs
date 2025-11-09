using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Line : BaseEntity
    {
        public int LineId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<Animal> Animals { get; set; } = new List<Animal>();
    }
}
