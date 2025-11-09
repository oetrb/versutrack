using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using VersuTrack.Data;
using VersuTrack.Models;

namespace VersuTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoomBookingsController : ControllerBase
    {
        private readonly VersuTrackContext _context;

        public RoomBookingsController(VersuTrackContext context)
        {
            _context = context;
        }

        // GET: api/RoomBookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomBooking>>> GetRoomBookings()
        {
            return await _context.RoomBookings.ToListAsync();
        }

        // GET: api/RoomBookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomBooking>> GetRoomBooking(int id)
        {
            var roomBooking = await _context.RoomBookings.FindAsync(id);

            if (roomBooking == null)
            {
                return NotFound();
            }

            return roomBooking;
        }

        // PUT: api/RoomBookings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRoomBooking(int id, RoomBooking roomBooking)
        {
            if (id != roomBooking.RoomBookingId)
            {
                return BadRequest();
            }

            _context.Entry(roomBooking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RoomBookingExists(id))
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

        // POST: api/RoomBookings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RoomBooking>> PostRoomBooking(RoomBooking roomBooking)
        {
            // Get current user ID from JWT claims
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
                return Unauthorized(new { message = "User not authenticated." });

            var isAdmin = User.IsInRole("Admin");

            // If user is not Admin → force their own ID (admins can book for other people)
            if (!isAdmin)
            {
                roomBooking.UserId = userId;
            }

            //prevent double-booking
            bool conflict = await _context.RoomBookings.AnyAsync(rb =>
                rb.RoomId == roomBooking.RoomId &&
                rb.StartTime < roomBooking.EndTime &&
                rb.EndTime > roomBooking.StartTime &&
                !rb.IsDeleted);

            if (conflict)
                return Conflict(new { message = "Room already booked for this time range." });

            _context.RoomBookings.Add(roomBooking);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRoomBooking", new { id = roomBooking.RoomBookingId }, roomBooking);
        }

        // DELETE: api/RoomBookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomBooking(int id)
        {
            var roomBooking = await _context.RoomBookings.FindAsync(id);
            if (roomBooking == null)
            {
                return NotFound();
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int currentUserId))
                return Unauthorized();

            var isAdmin = User.IsInRole("Admin");

            // Only the booking owner or Admin can delete
            if (!isAdmin && roomBooking.UserId != currentUserId)
                return Forbid();

            _context.RoomBookings.Remove(roomBooking);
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

        private bool RoomBookingExists(int id)
        {
            return _context.RoomBookings.Any(e => e.RoomBookingId == id);
        }

        //GET: api/roombookings/room/5
        [HttpGet("room/{roomId}")]
        public async Task<ActionResult<IEnumerable<RoomBooking>>> GetBookingsForRoom(int roomId)
        {
            return await _context.RoomBookings
                .Where(rb => rb.RoomId == roomId && !rb.IsDeleted)
                .ToListAsync();
        }

        //GET: api/roombookings/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<RoomBooking>>> GetMyBookings()
        {
            // Get current logged-in user ID from claims
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized(new { message = "User not authenticated." });

            if (!int.TryParse(userIdString, out int userId))
                return Unauthorized(new { message = "Invalid user ID." });

            // Return all bookings created by this user
            var myBookings = await _context.RoomBookings
                .Where(rb => rb.UserId == userId && !rb.IsDeleted)
                .ToListAsync();

            return myBookings;
        }
    }
}
