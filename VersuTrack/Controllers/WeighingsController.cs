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
    public class WeighingsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public WeighingsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Weighings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Weighing>>> GetWeighings()
        {
            return await _context.Weighings.ToListAsync();
        }

        // GET: api/Weighings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Weighing>> GetWeighing(int id)
        {
            var weighing = await _context.Weighings.FindAsync(id);

            if (weighing == null)
            {
                return NotFound();
            }

            return weighing;
        }

        // PUT: api/Weighings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWeighing(int id, Weighing weighing)
        {
            if (id != weighing.WeighingId)
            {
                return BadRequest();
            }

            _context.Entry(weighing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WeighingExists(id))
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

        // POST: api/Weighings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Weighing>> PostWeighing(Weighing weighing)
        {
            _context.Weighings.Add(weighing);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWeighing", new { id = weighing.WeighingId }, weighing);
        }

        // DELETE: api/Weighings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWeighing(int id)
        {
            var weighing = await _context.Weighings.FindAsync(id);
            if (weighing == null)
            {
                return NotFound();
            }

            _context.Weighings.Remove(weighing);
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

        private bool WeighingExists(int id)
        {
            return _context.Weighings.Any(e => e.WeighingId == id);
        }
    }
}
