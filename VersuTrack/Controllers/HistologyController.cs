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
    public class HistologyController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public HistologyController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Histology
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Histology>>> GetHistology()
        {
            return await _context.Histology.ToListAsync();
        }

        // GET: api/Histology/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Histology>> GetHistology(int id)
        {
            var histology = await _context.Histology.FindAsync(id);

            if (histology == null)
            {
                return NotFound();
            }

            return histology;
        }

        // PUT: api/Histology/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHistology(int id, Histology histology)
        {
            if (id != histology.HistologyId)
            {
                return BadRequest();
            }

            _context.Entry(histology).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HistologyExists(id))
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

        // POST: api/Histology
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Histology>> PostHistology(Histology histology)
        {
            _context.Histology.Add(histology);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetHistology", new { id = histology.HistologyId }, histology);
        }

        // DELETE: api/Histology/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHistology(int id)
        {
            var histology = await _context.Histology.FindAsync(id);
            if (histology == null)
            {
                return NotFound();
            }

            _context.Histology.Remove(histology);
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

        private bool HistologyExists(int id)
        {
            return _context.Histology.Any(e => e.HistologyId == id);
        }
    }
}
