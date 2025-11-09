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
    public class BreedingGroupsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public BreedingGroupsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/BreedingGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BreedingGroup>>> GetBreedingGroups()
        {
            return await _context.BreedingGroups.ToListAsync();
        }

        // GET: api/BreedingGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BreedingGroup>> GetBreedingGroup(int id)
        {
            var breedingGroup = await _context.BreedingGroups.FindAsync(id);

            if (breedingGroup == null)
            {
                return NotFound();
            }

            return breedingGroup;
        }

        // PUT: api/BreedingGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBreedingGroup(int id, BreedingGroup breedingGroup)
        {
            if (id != breedingGroup.BreedingGroupId)
            {
                return BadRequest();
            }

            _context.Entry(breedingGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BreedingGroupExists(id))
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

        // POST: api/BreedingGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BreedingGroup>> PostBreedingGroup(BreedingGroup breedingGroup)
        {
            _context.BreedingGroups.Add(breedingGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBreedingGroup", new { id = breedingGroup.BreedingGroupId }, breedingGroup);
        }

        // DELETE: api/BreedingGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBreedingGroup(int id)
        {
            var breedingGroup = await _context.BreedingGroups.FindAsync(id);
            if (breedingGroup == null)
            {
                return NotFound();
            }

            _context.BreedingGroups.Remove(breedingGroup);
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

        private bool BreedingGroupExists(int id)
        {
            return _context.BreedingGroups.Any(e => e.BreedingGroupId == id);
        }
    }
}
