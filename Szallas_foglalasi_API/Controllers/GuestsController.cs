using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.DTOs;
using Szallas_foglalasi_API.Models;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GuestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GuestResponseDto>>> GetGuests()
        {
            var guests = await _context.Guests
                .Select(g => new GuestResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    RegisteredAt = g.RegisteredAt,
                    BookingCount = _context.Bookings.Count(b => b.GuestId == g.Id)
                })
                .OrderBy(g => g.Name)
                .ToListAsync();

            return Ok(guests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GuestResponseDto>> GetGuest(int id)
        {
            var guest = await _context.Guests
                .Where(g => g.Id == id)
                .Select(g => new GuestResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Email = g.Email,
                    Phone = g.Phone,
                    RegisteredAt = g.RegisteredAt,
                    BookingCount = _context.Bookings.Count(b => b.GuestId == g.Id)
                })
                .FirstOrDefaultAsync();

            if (guest == null)
                return NotFound("A vendég nem található.");

            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult<GuestResponseDto>> CreateGuest(
    GuestCreateUpdateDto dto)
        {
            var email = dto.Email.Trim();

            bool emailExists = await _context.Guests
                .AnyAsync(g => g.Email == email);

            if (emailExists)
                return Conflict("Ezzel az e-mail-címmel már létezik vendég.");

            var guest = new Guest
            {
                Name = dto.Name.Trim(),
                Email = email,
                Phone = string.IsNullOrWhiteSpace(dto.Phone)
                    ? null
                    : dto.Phone.Trim()
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            var response = new GuestResponseDto
            {
                Id = guest.Id,
                Name = guest.Name,
                Email = guest.Email,
                Phone = guest.Phone,
                RegisteredAt = guest.RegisteredAt,
                BookingCount = 0
            };

            return CreatedAtAction(
                nameof(GetGuest),
                new { id = guest.Id },
                response);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestCreateUpdateDto dto)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound("A vendég nem található.");

            var email = dto.Email.Trim();

            bool emailExists = await _context.Guests
                .AnyAsync(g => g.Email == email && g.Id != id);

            if (emailExists)
                return Conflict("Ezzel az e-mail-címmel már létezik másik vendég.");

            guest.Name = dto.Name.Trim();
            guest.Email = email;
            guest.Phone = string.IsNullOrWhiteSpace(dto.Phone)
                ? null
                : dto.Phone.Trim();

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound("A vendég nem található.");

            bool hasBookings = await _context.Bookings
                .AnyAsync(b => b.GuestId == id);

            if (hasBookings)
                return Conflict("A vendég nem törölhető, mert már tartozik hozzá foglalás.");

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}