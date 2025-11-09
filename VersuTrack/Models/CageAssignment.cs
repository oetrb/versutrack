using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class CageAssignment : BaseEntity
    {
        public int CageAssignmentId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        [MaxLength(100)]
        public string? Purpose { get; set; }

        public int CageId { get; set; }
        public Cage Cage { get; set; } = null!;

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
    }
}
