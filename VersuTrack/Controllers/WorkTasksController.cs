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
using VersuTrack.Models.Requests;

namespace VersuTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WorkTasksController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public WorkTasksController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Worktasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetTasks()
        {
            return await _context.WorkTasks
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .Where(t => !t.IsDeleted)
                .ToListAsync();
        }

        // GET: api/Worktasks/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkTask>> GetTask(int id)
        {
            var task = await _context.WorkTasks
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .FirstOrDefaultAsync(t => t.WorkTaskId == id && !t.IsDeleted);

            if (task == null)
            {
                return NotFound();
            }

            return task;
        }

        // PUT: api/Worktasks/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTask(int id, WorkTask task)
        {
            if (id != task.WorkTaskId)
            {
                return BadRequest();
            }

            var existingTask = await _context.WorkTasks.FindAsync(id);

            if (existingTask == null || existingTask.IsDeleted)
            {
                return NotFound(new { message = $"Task {id} not found." });
            }

            if (!existingTask.IsCompleted && task.IsCompleted)
            {
                existingTask.DateCompleted = DateTime.UtcNow;
            }
            else if (existingTask.IsCompleted && !task.IsCompleted)
            {
                existingTask.DateCompleted = null;
            }

            existingTask.Title = task.Title;
            existingTask.Date = task.Date;
            existingTask.Priority = task.Priority;
            existingTask.AnimalId = task.AnimalId;
            existingTask.RoomId = task.RoomId;
            existingTask.FacilityId = task.FacilityId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(id))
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

        // POST: api/Tasks
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkTask>> PostTask(WorkTask task)
        {
            _context.WorkTasks.Add(task);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTask", new { id = task.WorkTaskId }, task);
        }

        // DELETE: api/Worktasks/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.WorkTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }

            _context.WorkTasks.Remove(task);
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

        private bool TaskExists(int id)
        {
            return _context.WorkTasks.Any(e => e.WorkTaskId == id);
        }

        // GET: api/animals/5/tasks
        [HttpGet("/api/animals/{animalId}/tasks")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetTasksForAnimal(int animalId)
        {
            var animalExists = await _context.Animals
                .AnyAsync(a => a.AnimalId == animalId && !a.IsDeleted);

            if (!animalExists)
            {
                return NotFound(new { message = $"Animal {animalId} not found" });
            }

            var tasks = await _context.WorkTasks
                .Where(t => t.AnimalId == animalId && !t.IsDeleted)
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        // POST: api/animals/5/tasks
        [HttpPost("/api/animals/{animalId}/tasks")]
        public async Task<ActionResult<WorkTask>> CreateTaskForAnimal(int animalId, WorkTask task)
        {
            var animal = await _context.Animals.FindAsync(animalId);
            if (animal == null)
            {
                return NotFound(new { message = $"Animal {animalId} not found" });
            }

            task.AnimalId = animalId;
            _context.WorkTasks.Add(task);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTasksForAnimal), new { animalId = animalId }, task);
        }

        // PATCH: api/worktasks/{id}/toggle
        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleTask(int id)
        {
            var task = await _context.WorkTasks.FindAsync(id);
            if (task == null)
            {
                return NotFound(new { message = $"Task {id} not found" });
            }

            task.IsCompleted = !task.IsCompleted;

            if (task.IsCompleted)
            {
                task.DateCompleted = DateTime.UtcNow;
            }
            else
            {
                task.DateCompleted = null;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The task was modified by another user." });
            }

            return Ok(new { task.WorkTaskId, task.Title, task.IsCompleted, task.DateCompleted });
        }

        // GET: api/worktasks/today
        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetTodaysTasks()
        {
            var today = DateTime.UtcNow.Date;

            var tasks = await _context.WorkTasks
                .Where(t => t.Date.Date == today && !t.IsCompleted)
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/animals/{animalId}/tasks/today
        [HttpGet("/api/animals/{animalId}/tasks/today")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetTodaysTasksForAnimal(int animalId)
        {
            var today = DateTime.UtcNow.Date;

            var tasks = await _context.WorkTasks
                .Where(t => t.AnimalId == animalId && t.Date.Date == today && !t.IsCompleted)
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/worktasks/overdue
        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetOverdueTasks()
        {
            var today = DateTime.UtcNow.Date;

            var tasks = await _context.WorkTasks
                .Where(t => t.Date.Date < today && !t.IsCompleted)
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/worktasks/upcoming?days=3
        [HttpGet("upcoming")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetUpcomingTasks([FromQuery] int days = 3)
        {
            var today = DateTime.UtcNow.Date;
            var until = today.AddDays(days);

            var tasks = await _context.WorkTasks
                .Where(t => t.Date.Date > today && t.Date.Date <= until && !t.IsCompleted)
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        //GET: api/worktasks/history
        [HttpGet("history")]
        public async Task<ActionResult<IEnumerable<WorkTask>>> GetTaskHistory()
        {
            var tasks = await _context.WorkTasks
                .Where(t => t.IsCompleted == true)
                .OrderByDescending(t => t.DateCompleted) // newly completed first
                .Include(t => t.Animal)
                .ThenInclude(a => a.Species)
                .ToListAsync();

            return Ok(tasks);
        }

        //POST: api/worktasks/multiple
        [HttpPost("multiple")]
        public async Task<ActionResult> CreateTasksForMultipleAnimals([FromBody] MultipleTaskRequest request)
        {
            if (request.AnimalIds == null || !request.AnimalIds.Any())
                return BadRequest("At least one animal must be selected.");

            var tasks = request.AnimalIds.Select(animalId => new WorkTask
            {
                Title = request.Title,
                Date = request.Date,
                Priority = request.Priority,
                IsCompleted = false,
                AnimalId = animalId,
                RoomId = request.RoomId,
                FacilityId = request.FacilityId
            }).ToList();

            _context.WorkTasks.AddRange(tasks);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Created {tasks.Count} tasks." });
        }
    }
}
