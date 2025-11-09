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

namespace VersuTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public TreatmentsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Treatments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Treatment>>> GetTreatments()
        {
            return await _context.Treatments
                .Include(t => t.Animal)
                .Include(t => t.Doctor)
                .Include(t => t.TreatmentSchedules)
                .ToListAsync();
        }

        // GET: api/Treatments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Treatment>> GetTreatment(int id)
        {
            var treatment = await _context.Treatments
                .Include(t => t.Animal)
                .Include(t => t.Doctor)
                .Include(t => t.TreatmentSchedules)
                .FirstOrDefaultAsync(t => t.TreatmentId == id);

            if (treatment == null)
            {
                return NotFound();
            }

            return treatment;
        }

        // PUT: api/Treatments/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTreatment(int id, Treatment treatment)
        {
            if (id != treatment.TreatmentId)
            {
                return BadRequest();
            }

            _context.Entry(treatment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TreatmentExists(id))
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

        // POST: api/Treatments
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Treatment>> PostTreatment(Treatment treatment)
        {
            _context.Treatments.Add(treatment);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTreatment", new { id = treatment.TreatmentId }, treatment);
        }

        // DELETE: api/Treatments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTreatment(int id)
        {
            var treatment = await _context.Treatments.FindAsync(id);
            if (treatment == null)
            {
                return NotFound();
            }

            _context.Treatments.Remove(treatment);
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

        private bool TreatmentExists(int id)
        {
            return _context.Treatments.Any(e => e.TreatmentId == id);
        }

        // GET: api/treatments/5/schedules
        [HttpGet("{treatmentId}/schedules")]
        public async Task<ActionResult<IEnumerable<TreatmentSchedule>>> GetSchedules(int treatmentId)
        {
            var schedules = await _context.TreatmentSchedules
                .Where(s => s.TreatmentId == treatmentId)
                .ToListAsync();

            return Ok(schedules);
        }

        // POST: api/treatments/5/schedules
        [HttpPost("{treatmentId}/schedules")]
        public async Task<ActionResult<TreatmentSchedule>> AddSchedule(int treatmentId, TreatmentSchedule schedule)
        {
            var treatment = await _context.Treatments.FindAsync(treatmentId);
            if (treatment == null)
            {
                return NotFound();
            }

            schedule.TreatmentId = treatmentId;
            _context.TreatmentSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSchedules), new { treatmentId = treatmentId }, schedule);
        }

        // PATCH: api/treatments/{treatmentId}/schedules/{scheduleId}
        [HttpPatch("{treatmentId}/schedules/{scheduleId}")]
        public async Task<IActionResult> UpdateScheduleField(
            int treatmentId,
            int scheduleId,
            [FromBody] Dictionary<string, string?> updates)
        {
            var schedule = await _context.TreatmentSchedules
                .FirstOrDefaultAsync(s => s.TreatmentId == treatmentId && s.TreatmentScheduleId == scheduleId);

            if (schedule == null)
            {
                return NotFound();
            }

            // Apply only the provided fields
            foreach (var update in updates)
            {
                switch (update.Key.ToLower())
                {
                    case "morning":
                        schedule.Morning = update.Value;
                        break;
                    case "noon":
                        schedule.Noon = update.Value;
                        break;
                    case "evening":
                        schedule.Evening = update.Value;
                        break;
                    case "notes":
                        schedule.Notes = update.Value;
                        break;
                    default:
                        return BadRequest(new { message = $"Field '{update.Key}' is not editable." });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(new { message = "The schedule was modified by another user." });
            }

            return Ok(schedule);
        }
    }
}
