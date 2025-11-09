using System.ComponentModel.DataAnnotations;

namespace VersuTrack.Models
{
    public class Treatment : BaseEntity
    {
        public int TreatmentId { get; set; }
        public DateTime Date { get; set; }
        public string? Symptoms { get; set; }
        public string? Diagnosis { get; set; }
        public string? Description { get; set; }
        [MaxLength(100)]
        public string? Medication { get; set; }
        [MaxLength(50)]
        public string? Dosage { get; set; }
        public string? FinalExamination { get; set; }

        public int AnimalId { get; set; }
        public Animal Animal { get; set; } = null!;
        public int? DoctorId { get; set; }
        public User? Doctor { get; set; }

        public ICollection<TreatmentSchedule> TreatmentSchedules { get; set; } = new List<TreatmentSchedule>();
    }
}
