
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.DTOs;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<AvailableRoomDto>>> GetAvailableRooms(
            DateTime checkIn,
            DateTime checkOut,
            int numberOfGuests)
        {
            if (checkOut.Date <= checkIn.Date)
            {
                return BadRequest("A távozás dátumának későbbinek kell lennie az érkezés dátumánál.");
            }

            if (numberOfGuests < 1)
            {
                return BadRequest("A vendégek száma legalább 1 kell legyen.");
            }

            var availableRooms = await _context.Rooms
                .Include(r => r.RoomType)
                .Where(r =>
                    r.IsActive &&
                    r.RoomType.Capacity >= numberOfGuests &&
                    !_context.Bookings.Any(b =>
                        b.RoomId == r.Id &&
                        b.Status != "Lemondott" &&
                        b.CheckIn < checkOut.Date &&
                        b.CheckOut > checkIn.Date))
                .Select(r => new AvailableRoomDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight
                })
                .OrderBy(r => r.Number)
                .ToListAsync();

            return Ok(availableRooms);
        }
    }
}
