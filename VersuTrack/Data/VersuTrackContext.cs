using Microsoft.EntityFrameworkCore;
using VersuTrack.Models;

namespace VersuTrack.Data
{
    public class VersuTrackContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public VersuTrackContext(DbContextOptions<VersuTrackContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Cage> Cages { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomBooking> RoomBookings { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<TreatmentSchedule> TreatmentSchedules {  get; set; }
        public DbSet<Species> Species { get; set; }
        public DbSet<Strain> Strains { get; set; }
        public DbSet<Line> Lines { get; set; }
        public DbSet<ResearchGroup> ResearchGroups { get; set; }
        public DbSet<Weighing> Weighings { get; set; }
        public DbSet<Histology> Histology { get; set; }
        public DbSet<Sample> SampleStorage { get; set; }
        public DbSet<Euthanasia> Euthanasia { get; set; }
        public DbSet<Approval> Approvals { get; set; }
        public DbSet<BreedingGroup> BreedingGroups { get; set; }
        public DbSet<Litter> Litters { get; set; }
        public DbSet<CageAssignment> CageAssignments { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<AnimalIdentifier> AnimalIdentifiers { get; set; }
        public DbSet<ProjectAnimal> ProjectAnimals { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WorkTask> WorkTasks { get; set; }
        public DbSet<AnimalColour> AnimalColours { get; set; }
        public DbSet<Facility> Facilities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Animal>()
                .HasIndex(a => a.AnimalNumber)
                .IsUnique();

            modelBuilder.Entity<Animal>()
                .Property(a => a.Sex)
                .HasConversion<string>();

            modelBuilder.Entity<Animal>()
                .Property(a => a.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Animal>()
                .Property(a => a.HealthStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Animal>()
                .Property(a => a.QuarantineStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Animal>()
                .Property(a => a.PathogenStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Animal>()
                .Property(a => a.BreedingStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Litter>()
                .Property(a => a.BirthType)
                .HasConversion<string>();

            modelBuilder.Entity<Project>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<ProjectAnimal>()
                .Property(a => a.RoleInProject)
                .HasConversion<string>();

            modelBuilder.Entity<ProjectMember>()
                .Property(m => m.RoleInProject)
                .HasConversion<string>();

            modelBuilder.Entity<WorkTask>()
                .Property(t => t.Priority)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<Sample>()
                .Property(s => s.Type)
                .HasConversion<string>();

            modelBuilder.Entity<AnimalIdentifier>()
                .HasOne(ai => ai.Animal)
                .WithMany(a => a.Identifiers)
                .HasForeignKey(ai => ai.AnimalId);

            modelBuilder.Entity<AnimalIdentifier>()
                .HasIndex(ai => new { ai.Type, ai.Value })
                .IsUnique();

            // Mother relationship
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Mother)
                .WithMany(m => m.MotherChildren)
                .HasForeignKey(a => a.MotherId)
                .OnDelete(DeleteBehavior.Restrict);

            // Father relationship
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Father)
                .WithMany(f => f.FatherChildren)
                .HasForeignKey(a => a.FatherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BreedingGroup>()
                .HasOne(bg => bg.Male)
                .WithMany(a => a.BreedingGroupsAsMale)
                .HasForeignKey(bg => bg.MaleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BreedingGroup>()
                .HasOne(bg => bg.Female)
                .WithMany(a => a.BreedingGroupsAsFemale)
                .HasForeignKey(bg => bg.FemaleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Litter>()
                .HasOne(l => l.Mother)
                .WithMany(a => a.LittersAsMother)
                .HasForeignKey(l => l.MotherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Litter>()
                .HasOne(l => l.Father)
                .WithMany(a => a.LittersAsFather)
                .HasForeignKey(l => l.FatherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Litter>()
                .HasMany(l => l.Offspring)
                .WithOne(a => a.Litter)
                .HasForeignKey(a => a.LitterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProjectAnimal>()
                .HasOne(pa => pa.Animal)
                .WithMany(a => a.ProjectAnimals)
                .HasForeignKey(pa => pa.AnimalId);

            modelBuilder.Entity<ProjectAnimal>()
                .HasOne(pa => pa.Project)
                .WithMany(p => p.ProjectAnimals)
                .HasForeignKey(pa => pa.ProjectId);

            modelBuilder.Entity<RoomBooking>()
                .HasOne(rb => rb.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(rb => rb.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RoomBooking>()
                .HasOne(rb => rb.User)
                .WithMany()
                .HasForeignKey(rb => rb.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalColour>()
                .HasOne(ac => ac.Animal)
                .WithMany(a => a.Colours)
                .HasForeignKey(ac => ac.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Document>(entity =>
            {
                entity.Property(d => d.Title).HasMaxLength(255).IsRequired();
                entity.Property(d => d.DocType).HasConversion<string>().HasMaxLength(50);
                entity.Property(d => d.Version).HasMaxLength(20).HasDefaultValue("1.0");
                entity.Property(d => d.Hash).HasMaxLength(256).IsRequired();
                entity.Property(d => d.RelativePath).HasMaxLength(512).IsRequired();
                entity.Property(d => d.ContentType).HasMaxLength(100).IsRequired();
                entity.Property(d => d.UploadedBy).HasMaxLength(100).IsRequired();
                entity.Property(d => d.ConfidentialityLevel).HasMaxLength(50);

                // Relationships
                entity.HasOne(d => d.Project)
                      .WithMany(p => p.Documents)
                      .HasForeignKey(d => d.ProjectId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Animal)
                      .WithMany(a => a.Documents)
                      .HasForeignKey(d => d.AnimalId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.Room)
                      .WithMany(r => r.Documents)
                      .HasForeignKey(d => d.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            // Apply global soft-delete filter for all entities inheriting BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(VersuTrackContext)
                        .GetMethod(nameof(SetSoftDeleteFilter),
                                   System.Reflection.BindingFlags.NonPublic |
                                   System.Reflection.BindingFlags.Static)!
                        .MakeGenericMethod(entityType.ClrType);

                    method.Invoke(null, new object[] { modelBuilder });
                }
            }
        }

        //Filter soft-deleted entries in queries; to include them use IgnoreQueryFilters() when querying
        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
        }

        // Intercept SaveChanges to convert deletes into soft deletes
        public override int SaveChanges()
        {
            HandleSoftDelete();
            HandleAuditFields();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            HandleSoftDelete();
            HandleAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void HandleSoftDelete()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                }
            }
        }

        private void HandleAuditFields()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();
            var username = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "system";

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    entry.Entity.CreatedBy = username;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedAt = DateTime.UtcNow;
                    entry.Entity.ModifiedBy = username;
                }
            }
        }
    }
}
