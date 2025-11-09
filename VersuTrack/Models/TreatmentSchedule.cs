using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class TreatmentSchedule : BaseEntity
    {
        public int TreatmentScheduleId { get; set; }
        public DateTime Date { get; set; }
        [MaxLength(100)]
        public string? Morning {  get; set; }
        [MaxLength(100)]
        public string? Noon { get; set; }
        [MaxLength(100)]
        public string? Evening { get; set; }
        [MaxLength(300)]
        public string? Notes { get; set; }

        public int TreatmentId { get; set; }
        public Treatment Treatment { get; set; } = null!;
    }
}
