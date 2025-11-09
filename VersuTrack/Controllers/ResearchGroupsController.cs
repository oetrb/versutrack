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
    public class ResearchGroupsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public ResearchGroupsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/ResearchGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResearchGroup>>> GetResearchGroups()
        {
            return await _context.ResearchGroups.ToListAsync();
        }

        // GET: api/ResearchGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ResearchGroup>> GetResearchGroup(int id)
        {
            var researchGroup = await _context.ResearchGroups.FindAsync(id);

            if (researchGroup == null)
            {
                return NotFound();
            }

            return researchGroup;
        }

        // PUT: api/ResearchGroups/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutResearchGroup(int id, ResearchGroup researchGroup)
        {
            if (id != researchGroup.ResearchGroupId)
            {
                return BadRequest();
            }

            _context.Entry(researchGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ResearchGroupExists(id))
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

        // POST: api/ResearchGroups
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ResearchGroup>> PostResearchGroup(ResearchGroup researchGroup)
        {
            _context.ResearchGroups.Add(researchGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetResearchGroup", new { id = researchGroup.ResearchGroupId }, researchGroup);
        }

        // DELETE: api/ResearchGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteResearchGroup(int id)
        {
            var researchGroup = await _context.ResearchGroups.FindAsync(id);
            if (researchGroup == null)
            {
                return NotFound();
            }

            _context.ResearchGroups.Remove(researchGroup);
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

        private bool ResearchGroupExists(int id)
        {
            return _context.ResearchGroups.Any(e => e.ResearchGroupId == id);
        }
    }
}
