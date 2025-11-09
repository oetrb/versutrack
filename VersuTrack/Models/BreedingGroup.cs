namespace VersuTrack.Models
{
    public class BreedingGroup : BaseEntity
    {
        public int BreedingGroupId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Comment { get; set; }

        public int MaleId { get; set; }
        public Animal Male { get; set; } = null!;

        public int FemaleId { get; set; }
        public Animal Female { get; set; } = null!;
    }
}
