using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VersuTrack.Data;
using VersuTrack.Models;
using VersuTrack.Services;

namespace VersuTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalsController : ControllerBase
    {
        private readonly VersuTrackContext _context;
        private readonly IVisibilityService _visibility;

        public AnimalsController(VersuTrackContext context, IVisibilityService visibility)
        {
            _context = context;
            _visibility = visibility;
        }

        // GET: api/Animals
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Animal>>> GetAnimals()
        {
            return await _context.Animals
                .Include(a => a.Identifiers)
                .Include(a => a.Colours)
                .Include(a => a.ProjectAnimals)
                .ThenInclude(pa => pa.Project)
                .Include(a => a.Cage)
                .ThenInclude(c => c.Room)
                .ThenInclude(r => r.Location)
                .Where(a => !a.IsDeleted)
                .ToListAsync();

            //var scoped = _visibility.ScopeAnimals(query);
            //return await scoped.ToListAsync();     //same with other gets
        }

        // GET: api/Animals/5
        [Authorize] //(Roles = $"{Roles.Admin},{Roles.FacilityManager},{Roles.Veterinarian},{Roles.PI}") inside []
        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> GetAnimal(int id)
        {
            var animal = await _context.Animals
                .Include(a => a.Identifiers)
                .Include(a => a.Colours)
                .Include(a => a.ProjectAnimals)
                .ThenInclude(pa => pa.Project)
                .Include(a => a.Cage)
                .ThenInclude(c => c.Room)
                .ThenInclude(r => r.Location)
                .FirstOrDefaultAsync(a => a.AnimalId == id && !a.IsDeleted);

            if (animal == null)
            {
                return NotFound();
            }

            return animal;
        }

        // PUT: api/Animals/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnimal(int id, Animal animal)
        {
            if (id != animal.AnimalId)
            {
                return BadRequest();
            }

            _context.Entry(animal).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnimalExists(id))
                {
                    return NotFound();
                }
                else
                {
                    return Conflict(new { message = "The record was modified by another user." });
                }
            }

            return NoContent();
        }

        // POST: api/Animals
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Animal>> PostAnimal(Animal animal)
        {
            if (_context.Animals.Any(a => a.AnimalNumber == animal.AnimalNumber))
                return BadRequest("AnimalNumber must be unique.");

            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAnimal", new { id = animal.AnimalId }, animal);
        }

        // DELETE: api/Animals/5
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnimal(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null)
            {
                return NotFound();
            }

            _context.Animals.Remove(animal);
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

        private bool AnimalExists(int id)
        {
            return _context.Animals.Any(e => e.AnimalId == id);
        }

        // POST: api/animals/{id}/identifiers
        [Authorize]
        [HttpPost("{id}/identifiers")]
        public async Task<IActionResult> AddIdentifier(int id, AnimalIdentifier identifier)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null) return NotFound();

            identifier.AnimalId = id;
            _context.AnimalIdentifiers.Add(identifier);
            await _context.SaveChangesAsync();

            return Ok(identifier);
        }

        // DELETE: api/animals/{animalId}/identifiers/{identifierId}
        [Authorize]
        [HttpDelete("{animalId}/identifiers/{identifierId}")]
        public async Task<IActionResult> RemoveIdentifier(int animalId, int identifierId)
        {
            var identifier = await _context.AnimalIdentifiers
                .FirstOrDefaultAsync(ai => ai.AnimalId == animalId && ai.AnimalIdentifierId == identifierId);

            if (identifier == null) return NotFound();

            _context.AnimalIdentifiers.Remove(identifier);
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

        // GET: api/animals/{id}/projects
        [Authorize]
        [HttpGet("{id}/projects")]
        public async Task<ActionResult<IEnumerable<ProjectAnimal>>> GetAnimalProjects(int id)
        {
            var animal = await _context.Animals
                .Include(a => a.ProjectAnimals)
                .ThenInclude(pa => pa.Project)
                .FirstOrDefaultAsync(a => a.AnimalId == id && !a.IsDeleted);

            if (animal == null)
                return NotFound();

            return Ok(animal.ProjectAnimals);
        }

        // POST: api/animals/{id}/projects
        [Authorize]
        [HttpPost("{id}/projects")]
        public async Task<IActionResult> AssignAnimalToProject(int id, ProjectAnimal assignment)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal == null || animal.IsDeleted)
                return NotFound();

            // Check project exists
            var project = await _context.Projects.FindAsync(assignment.ProjectId);
            if (project == null || project.IsDeleted)
                return NotFound("Project not found");

            // Prevent duplicates
            bool alreadyAssigned = await _context.ProjectAnimals
                .AnyAsync(pa => pa.AnimalId == id && pa.ProjectId == assignment.ProjectId && pa.ToDate == null);
            if (alreadyAssigned)
                return BadRequest("Animal is already assigned to this project.");

            // Create new assignment
            assignment.AnimalId = id;
            assignment.FromDate = DateTime.UtcNow;

            _context.ProjectAnimals.Add(assignment);
            await _context.SaveChangesAsync();

            return Ok(assignment);
        }

        // DELETE: api/animals/{id}/projects/{projectId}
        [Authorize]
        [HttpDelete("{id}/projects/{projectId}")]
        public async Task<IActionResult> RemoveAnimalFromProject(int id, int projectId)
        {
            var assignment = await _context.ProjectAnimals
                .FirstOrDefaultAsync(pa => pa.AnimalId == id && pa.ProjectId == projectId && pa.ToDate == null);

            if (assignment == null)
                return NotFound();

            // Instead of deleting, close assignment with end date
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

        //POST: api/animals/{id}/colours
        [Authorize]
        [HttpPost("{id}/colours")]
        public async Task<ActionResult<AnimalColour>> AddColour(int id, AnimalColour colour)
        {
            var animal = await _context.Animals
                .FirstOrDefaultAsync(a => a.AnimalId == id && !a.IsDeleted);

            if (animal == null)
                return NotFound(new { message = "Animal not found." });

            colour.AnimalId = id;
            _context.AnimalColours.Add(colour);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAnimal), new { id }, colour);
        }

        //PUT: api/animals/{id}/colours/{colourId}
        [Authorize]
        [HttpPut("{animalId}/colours/{colourId}")]
        public async Task<IActionResult> UpdateColour(int animalId, int colourId, AnimalColour updatedColour)
        {
            var colour = await _context.AnimalColours
                .FirstOrDefaultAsync(c => c.AnimalColourId == colourId && c.AnimalId == animalId && !c.IsDeleted);

            if (colour == null)
                return NotFound(new { message = "Colour not found." });

            colour.Part = updatedColour.Part;
            colour.Colour = updatedColour.Colour;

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

        //DELETE: api/animals/{id}/colours/{colourId}
        [Authorize]
        [HttpDelete("{animalId}/colours/{colourId}")]
        public async Task<IActionResult> DeleteColour(int animalId, int colourId)
        {
            var colour = await _context.AnimalColours
                .FirstOrDefaultAsync(c => c.AnimalColourId == colourId && c.AnimalId == animalId && !c.IsDeleted);

            if (colour == null)
                return NotFound(new { message = "Colour not found." });

            _context.AnimalColours.Remove(colour);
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
