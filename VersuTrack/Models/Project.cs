using System.ComponentModel.DataAnnotations;
using VersuTrack.Models.Enums;

namespace VersuTrack.Models
{
    public class Project : BaseEntity
    {
        public int ProjectId { get; set; }
        [MaxLength(50)]
        public string ProjectCode { get; set; } = string.Empty;
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        [MaxLength(50)]
        public ProjectStatus? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        //Monitoring & Compliance
        public int AnimalsPlanned { get; set; }
        public int AnimalsUsed { get; set; }
        public int ProceduresUsed { get; set; }
        public string? RiskLevel { get; set; }
        public string? PathogenRequirements { get; set; }
        public string? RequiredSOPs { get; set; }

        public int? ResearchGroupId { get; set; }
        public ResearchGroup? ResearchGroup { get; set; }

        public int FacilityId { get; set; }
        public Facility Facility { get; set; } = null!;

        public ICollection<Document> Documents { get; set; } = new List<Document>();
        public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
        public ICollection<ProjectAnimal> ProjectAnimals { get; set; } = new List<ProjectAnimal>();
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
    }
}
