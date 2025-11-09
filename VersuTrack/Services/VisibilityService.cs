using VersuTrack.Auth;
using VersuTrack.Data;
using VersuTrack.Models;

namespace VersuTrack.Services
{
    public interface IVisibilityService
    {
        IQueryable<Animal> ScopeAnimals(IQueryable<Animal> query);
        IQueryable<Project> ScopeProjects(IQueryable<Project> query);
    }

    public class VisibilityService : IVisibilityService
    {
        private readonly ICurrentUserService _current;
        private readonly VersuTrackContext _db;

        public VisibilityService(ICurrentUserService current, VersuTrackContext db)
        {
            _current = current;
            _db = db;
        }

        public IQueryable<Animal> ScopeAnimals(IQueryable<Animal> query)
        {
            // Facility-wide roles can see all
            if (_current.IsInRole(Roles.Admin) ||
                _current.IsInRole(Roles.FacilityManager) ||
                _current.IsInRole(Roles.Veterinarian) ||
                _current.IsInRole(Roles.Compliance))
            {
                return query.Where(a => !a.IsDeleted);
            }

            // Project-scoped roles: only animals in user's projects
            if (_current.IsInRole(Roles.PI) || _current.IsInRole(Roles.ProjectMember))
            {
                var userId = _current.UserId ?? -1;

                var userProjectIds = _db.ProjectMembers
                    .Where(pm => pm.UserId == userId && !pm.IsDeleted)
                    .Select(pm => pm.ProjectId);

                return query.Where(a => !a.IsDeleted &&
                                        a.ProjectAnimals.Any(pa => userProjectIds.Contains(pa.ProjectId)));
            }

            // Default: Guest sees nothing
            return query.Where(a => false);
        }

        public IQueryable<Project> ScopeProjects(IQueryable<Project> query)
        {
            if (_current.IsInRole(Roles.Admin) ||
                _current.IsInRole(Roles.FacilityManager) ||
                _current.IsInRole(Roles.Veterinarian) ||
                _current.IsInRole(Roles.Compliance))
            {
                return query.Where(p => !p.IsDeleted);
            }

            if (_current.IsInRole(Roles.PI) || _current.IsInRole(Roles.ProjectMember))
            {
                var userId = _current.UserId ?? -1;
                var userProjectIds = _db.ProjectMembers
                    .Where(pm => pm.UserId == userId && !pm.IsDeleted)
                    .Select(pm => pm.ProjectId);

                return query.Where(p => !p.IsDeleted && userProjectIds.Contains(p.ProjectId));
            }

            return query.Where(p => false);
        }
    }
}
