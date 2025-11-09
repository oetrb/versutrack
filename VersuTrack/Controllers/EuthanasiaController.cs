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
    public class EuthanasiaController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public EuthanasiaController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/Euthanasia
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Euthanasia>>> GetEuthanasia()
        {
            return await _context.Euthanasia.ToListAsync();
        }

        // GET: api/Euthanasia/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Euthanasia>> GetEuthanasia(int id)
        {
            var euthanasia = await _context.Euthanasia.FindAsync(id);

            if (euthanasia == null)
            {
                return NotFound();
            }

            return euthanasia;
        }

        // PUT: api/Euthanasia/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEuthanasia(int id, Euthanasia euthanasia)
        {
            if (id != euthanasia.EuthanasiaId)
            {
                return BadRequest();
            }

            _context.Entry(euthanasia).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EuthanasiaExists(id))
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

        // POST: api/Euthanasia
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Euthanasia>> PostEuthanasia(Euthanasia euthanasia)
        {
            _context.Euthanasia.Add(euthanasia);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEuthanasia", new { id = euthanasia.EuthanasiaId }, euthanasia);
        }

        // DELETE: api/Euthanasia/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEuthanasia(int id)
        {
            var euthanasia = await _context.Euthanasia.FindAsync(id);
            if (euthanasia == null)
            {
                return NotFound();
            }

            _context.Euthanasia.Remove(euthanasia);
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

        private bool EuthanasiaExists(int id)
        {
            return _context.Euthanasia.Any(e => e.EuthanasiaId == id);
        }
    }
}
