using Microsoft.EntityFrameworkCore;

namespace VersuTrack.Models
{
    public class Weighing : BaseEntity
    {
        public int WeighingId { get; set; }
        public DateTime Date { get; set; }
        [Precision(5, 2)]
        public decimal Weight { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
    }
}
