using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VersuTrack.Data;
using VersuTrack.Models;
using VersuTrack.Services;

namespace VersuTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly VersuTrackContext _context;
        private readonly IVisibilityService _visibility;

        public ProjectsController(VersuTrackContext context, IVisibilityService visibility)
        {
            _context = context;
            _visibility = visibility;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetProjects()
        {
            return await _context.Projects
                .Include(p => p.ProjectAnimals)
                    .ThenInclude(pa => pa.Animal)
                .Include(p => p.ProjectMembers)
                //.Include(p => p.Approvals)
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            //var scoped = _visibility.ScopeAnimals(query);
            //return await scoped.ToListAsync();     //same with other gets
        }

        // GET: api/projects/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Project>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectAnimals).ThenInclude(pa => pa.Animal)
                .Include(p => p.ProjectMembers)
                //.Include(p => p.ProjectApprovals)
                .FirstOrDefaultAsync(p => p.ProjectId == id && !p.IsDeleted);

            if (project == null)
                return NotFound();

            return project;
        }

        // POST: api/projects
        [HttpPost]
        public async Task<ActionResult<Project>> PostProject(Project project)
        {
            // Ensure unique Code
            if (_context.Projects.Any(p => p.ProjectCode == project.ProjectCode))
                return BadRequest("Project code must be unique.");

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProject), new { id = project.ProjectId }, project);
        }

        // PUT: api/projects/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProject(int id, Project project)
        {
            if (id != project.ProjectId)
                return BadRequest();

            _context.Entry(project).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Projects.Any(p => p.ProjectId == id))
                    return NotFound();
                else
                    return Conflict(new { message = "The record was modified by another user." });
            }

            return NoContent();
        }

        // DELETE (soft): api/projects/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
                return NotFound();

            project.IsDeleted = true;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The record was modified by another user." });
            }

            return NoContent();
        }

        // GET: api/projects/{id}/animals
        [HttpGet("{id}/animals")]
        public async Task<ActionResult<IEnumerable<ProjectAnimal>>> GetProjectAnimals(int id)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectAnimals).ThenInclude(pa => pa.Animal)
                .FirstOrDefaultAsync(p => p.ProjectId == id && !p.IsDeleted);

            if (project == null)
                return NotFound();

            return Ok(project.ProjectAnimals);
        }

        // POST: api/projects/{id}/animals
        [HttpPost("{id}/animals")]
        public async Task<IActionResult> AssignAnimalToProject(int id, ProjectAnimal assignment)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null || project.IsDeleted)
                return NotFound();

            var animal = await _context.Animals.FindAsync(assignment.AnimalId);
            if (animal == null || animal.IsDeleted)
                return NotFound("Animal not found");

            // Prevent duplicates
            bool alreadyAssigned = await _context.ProjectAnimals
                .AnyAsync(pa => pa.AnimalId == assignment.AnimalId && pa.ProjectId == id && pa.ToDate == null);
            if (alreadyAssigned)
                return BadRequest("Animal is already assigned to this project.");

            assignment.ProjectId = id;
            assignment.FromDate = DateTime.UtcNow;

            _context.ProjectAnimals.Add(assignment);
            await _context.SaveChangesAsync();

            return Ok(assignment);
        }

        // DELETE: api/projects/{id}/animals/{animalId}
        [HttpDelete("{id}/animals/{animalId}")]
        public async Task<IActionResult> RemoveAnimalFromProject(int id, int animalId)
        {
            var assignment = await _context.ProjectAnimals
                .FirstOrDefaultAsync(pa => pa.ProjectId == id && pa.AnimalId == animalId && pa.ToDate == null);

            if (assignment == null)
                return NotFound();

            assignment.ToDate = DateTime.UtcNow;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The record was modified by another user." });
            }

            return NoContent();
        }

        // GET: api/projects/{id}/members
        [HttpGet("{id}/members")]
        public async Task<ActionResult<IEnumerable<ProjectMember>>> GetProjectMembers(int id)
        {
            var project = await _context.Projects
                .Include(p => p.ProjectMembers)
                .FirstOrDefaultAsync(p => p.ProjectId == id && !p.IsDeleted);

            if (project == null)
                return NotFound();

            return Ok(project.ProjectMembers);
        }

        // POST: api/projects/{id}/members
        [HttpPost("{id}/members")]
        public async Task<IActionResult> AddProjectMember(int id, ProjectMember member)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null || project.IsDeleted)
                return NotFound("Project not found");

            member.ProjectId = id;

            _context.ProjectMembers.Add(member);
            await _context.SaveChangesAsync();

            return Ok(member);
        }

        // DELETE: api/projects/{id}/members/{memberId}
        [HttpDelete("{id}/members/{memberId}")]
        public async Task<IActionResult> RemoveProjectMember(int id, int memberId)
        {
            var member = await _context.ProjectMembers
                .FirstOrDefaultAsync(m => m.ProjectId == id && m.ProjectMemberId == memberId);

            if (member == null)
                return NotFound();

            _context.ProjectMembers.Remove(member);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The record was modified by another user." });
            }

            return NoContent();
        }
    }
}
