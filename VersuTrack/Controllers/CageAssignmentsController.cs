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
    public class CageAssignmentsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public CageAssignmentsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/CageAssignments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CageAssignment>>> GetCageAssignments()
        {
            return await _context.CageAssignments.ToListAsync();
        }

        // GET: api/CageAssignments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CageAssignment>> GetCageAssignment(int id)
        {
            var cageAssignment = await _context.CageAssignments.FindAsync(id);

            if (cageAssignment == null)
            {
                return NotFound();
            }

            return cageAssignment;
        }

        // PUT: api/CageAssignments/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCageAssignment(int id, CageAssignment cageAssignment)
        {
            if (id != cageAssignment.CageAssignmentId)
            {
                return BadRequest();
            }

            _context.Entry(cageAssignment).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CageAssignmentExists(id))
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

        // POST: api/CageAssignments
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CageAssignment>> PostCageAssignment(CageAssignment cageAssignment)
        {
            _context.CageAssignments.Add(cageAssignment);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCageAssignment", new { id = cageAssignment.CageAssignmentId }, cageAssignment);
        }

        // DELETE: api/CageAssignments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCageAssignment(int id)
        {
            var cageAssignment = await _context.CageAssignments.FindAsync(id);
            if (cageAssignment == null)
            {
                return NotFound();
            }

            _context.CageAssignments.Remove(cageAssignment);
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

        private bool CageAssignmentExists(int id)
        {
            return _context.CageAssignments.Any(e => e.CageAssignmentId == id);
        }
    }
}
