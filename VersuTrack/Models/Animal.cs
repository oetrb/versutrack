using System.ComponentModel.DataAnnotations;
using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class Animal : BaseEntity
    {
        public int AnimalId { get; set; }
        [MaxLength(50)]
        public string AnimalNumber { get; set; } = string.Empty;
        [MaxLength(1)]
        public Sex Sex { get; set; } = Sex.U;
        public DateTime? BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }
        [MaxLength(100)]
        public string? Genotype { get; set; }
        public bool? IsCastrated { get; set; }
        [MaxLength(100)]
        public AnimalStatus? Status { get; set; }
        public HealthStatus? HealthStatus { get; set; }
        public QuarantineStatus? QuarantineStatus { get; set; }
        public PathogenStatus? PathogenStatus { get; set; }
        public BreedingStatus? BreedingStatus { get; set; }
        public string? Comment { get; set; }
        [MaxLength(100)]
        public string? Origin { get; set; }
        [MaxLength(20)]
        public string? Generation { get; set; }
        public DateTime? EntryDate { get; set; }
        public DateTime? ExitDate { get; set; }

        // Relationships
        public int? MotherId { get; set; }
        public Animal? Mother { get; set; }

        public int? FatherId { get; set; }
        public Animal? Father { get; set; }

        public int? LitterId { get; set; }
        public Litter? Litter { get; set; }

        public int? CageId { get; set; }
        public Cage? Cage { get; set; }

        public int? SpeciesId { get; set; }
        public Species? Species { get; set; }

        public int? StrainId { get; set; }
        public Strain? Strain { get; set; }

        public int? LineId { get; set; }
        public Line? Line { get; set; }

        public int? ResearchGroupId { get; set; }
        public ResearchGroup? ResearchGroup { get; set; }

        public int? ApprovalId { get; set; }
        public Approval? Approval { get; set; }

        // Navigation collections
        public ICollection<AnimalIdentifier> Identifiers { get; set; } = new List<AnimalIdentifier>();
        public ICollection<AnimalColour> Colours { get; set; } = new List<AnimalColour>();
        public ICollection<CageAssignment> CageAssignments { get; set; } = new List<CageAssignment>();
        public ICollection<Treatment> Treatments { get; set; } = new List<Treatment>();
        public ICollection<Weighing> Weighings { get; set; } = new List<Weighing>();
        public ICollection<Sample> Samples { get; set; } = new List<Sample>();
        public ICollection<Histology> Histology { get; set; } = new List<Histology>();
        public ICollection<Euthanasia> Euthanasia { get; set; } = new List<Euthanasia>();
        public ICollection<Animal> MotherChildren { get; set; } = new List<Animal>();
        public ICollection<Animal> FatherChildren { get; set; } = new List<Animal>();
        public ICollection<BreedingGroup> BreedingGroupsAsMale { get; set; } = new List<BreedingGroup>();
        public ICollection<BreedingGroup> BreedingGroupsAsFemale { get; set; } = new List<BreedingGroup>();
        public ICollection<Litter> LittersAsMother { get; set; } = new List<Litter>();
        public ICollection<Litter> LittersAsFather { get; set; } = new List<Litter>();
        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<ProjectAnimal> ProjectAnimals { get; set; } = new List<ProjectAnimal>();
        public ICollection<WorkTask> WorkTasks { get; set; } = new List<WorkTask>();
    }
}
