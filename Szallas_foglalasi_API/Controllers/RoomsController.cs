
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomResponseDto>>> GetRooms()
        {
            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight,
                    IsActive = r.IsActive
                })
                .OrderBy(r => r.Number)
                .ToListAsync();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomResponseDto>> GetRoom(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.Id == id)
                .Select(r => new RoomResponseDto
                {
                    Id = r.Id,
                    Number = r.Number,
                    Floor = r.Floor,
                    RoomTypeId = r.RoomTypeId,
                    RoomTypeName = r.RoomType.Name,
                    Capacity = r.RoomType.Capacity,
                    PricePerNight = r.RoomType.PricePerNight,
                    IsActive = r.IsActive
                })
                .FirstOrDefaultAsync();

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            return Ok(room);
        }

        [HttpPost]
        public async Task<ActionResult<RoomResponseDto>> CreateRoom(
    RoomCreateUpdateDto dto)
        {
            bool numberExists = await _context.Rooms
                .AnyAsync(r => r.Number == dto.Number);

            if (numberExists)
                return Conflict("Ilyen szobaszám már létezik.");

            var roomType = await _context.RoomTypes
                .FindAsync(dto.RoomTypeId);

            if (roomType == null)
                return BadRequest("A megadott szobatípus nem létezik.");

            var room = new Models.Room
            {
                Number = dto.Number,
                Floor = dto.Floor,
                RoomTypeId = dto.RoomTypeId,
                IsActive = dto.IsActive
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            var response = new RoomResponseDto
            {
                Id = room.Id,
                Number = room.Number,
                Floor = room.Floor,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                IsActive = room.IsActive
            };

            return CreatedAtAction(
                nameof(GetRoom),
                new { id = room.Id },
                response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(
        int id, RoomCreateUpdateDto dto)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            bool numberExists = await _context.Rooms
                .AnyAsync(r => r.Number == dto.Number && r.Id != id);

            if (numberExists)
                return Conflict("Ilyen szobaszám már létezik.");

            var roomType = await _context.RoomTypes
                .FindAsync(dto.RoomTypeId);

            if (roomType == null)
                return BadRequest("A megadott szobatípus nem létezik.");

            room.Number = dto.Number;
            room.Floor = dto.Floor;
            room.RoomTypeId = dto.RoomTypeId;
            room.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (room == null)
                return NotFound("A keresett szoba nem található.");

            if (room.Bookings.Any())
                return Conflict("A szoba nem törölhető, mert foglalások tartoznak hozzá.");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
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
