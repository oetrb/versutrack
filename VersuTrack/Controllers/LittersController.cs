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
    public class LittersController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public LittersController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Litters
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Litter>>> GetLitters()
        {
            return await _context.Litters.ToListAsync();
        }

        // GET: api/Litters/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Litter>> GetLitter(int id)
        {
            var litter = await _context.Litters.FindAsync(id);

            if (litter == null)
            {
                return NotFound();
            }

            return litter;
        }

        // PUT: api/Litters/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLitter(int id, Litter litter)
        {
            if (id != litter.LitterId)
            {
                return BadRequest();
            }

            _context.Entry(litter).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LitterExists(id))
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

        // POST: api/Litters
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Litter>> PostLitter(Litter litter)
        {
            _context.Litters.Add(litter);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLitter", new { id = litter.LitterId }, litter);
        }

        // DELETE: api/Litters/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLitter(int id)
        {
            var litter = await _context.Litters.FindAsync(id);
            if (litter == null)
            {
                return NotFound();
            }

            _context.Litters.Remove(litter);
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

        private bool LitterExists(int id)
        {
            return _context.Litters.Any(e => e.LitterId == id);
        }
    }
}
