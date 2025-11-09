using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class Litter : BaseEntity
    {
        public int LitterId { get; set; }
        public DateTime LitterDate { get; set; }
        public BirthType? BirthType { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public string? Comment { get; set; }

        public int MotherId { get; set; }
        public Animal Mother { get; set; } = null!;

        public int FatherId { get; set; }
        public Animal Father { get; set; } = null!;

        public ICollection<Animal> Offspring { get; set; } = new List<Animal>();
    }
}
