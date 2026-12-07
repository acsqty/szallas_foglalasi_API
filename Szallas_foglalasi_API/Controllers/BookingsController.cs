using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.DTOs;
using Szallas_foglalasi_API.Models;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<BookingResponseDto>> CreateBooking(BookingCreateDto dto)
        {
            if (dto.CheckOut.Date <= dto.CheckIn.Date)
            {
                return BadRequest("A távozás dátumának későbbinek kell lennie az érkezés dátumánál.");
            }

            var guest = await _context.Guests.FindAsync(dto.GuestId);

            if (guest == null)
            {
                return NotFound("A megadott vendég nem található.");
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.Id == dto.RoomId);

            if (room == null)
            {
                return NotFound("A megadott szoba nem található.");
            }
             
            if (!room.IsActive)
            {
                return BadRequest("Ez a szoba jelenleg nem foglalható.");
            }

            if (dto.NumberOfGuests > room.RoomType.Capacity)
            {
                return BadRequest("A vendégek száma meghaladja a szoba kapacitását.");
            }

            bool hasConflict = await _context.Bookings.AnyAsync(b =>
                b.RoomId == dto.RoomId &&
                b.Status != "Lemondott" &&
                b.CheckIn < dto.CheckOut.Date &&
                b.CheckOut > dto.CheckIn.Date);

            if (hasConflict)
            {
                return Conflict("A szoba a megadott időszakban már foglalt.");
            }

            int nights = (dto.CheckOut.Date - dto.CheckIn.Date).Days;
            decimal totalPrice = nights * room.RoomType.PricePerNight;

            var booking = new Booking
            {
                GuestId = dto.GuestId,
                RoomId = dto.RoomId,
                CheckIn = dto.CheckIn.Date,
                CheckOut = dto.CheckOut.Date,
                NumberOfGuests = dto.NumberOfGuests,
                Status = "Függő",
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            var response = new BookingResponseDto
            {
                Id = booking.Id,
                GuestId = booking.GuestId,
                RoomId = booking.RoomId,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                NumberOfGuests = booking.NumberOfGuests,
                Status = booking.Status,
                TotalPrice = booking.TotalPrice,
                CreatedAt = booking.CreatedAt
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}