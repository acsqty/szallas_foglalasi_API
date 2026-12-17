using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.DTOs;
using Szallas_foglalasi_API.Models;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomTypesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RoomTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomTypeResponseDto>>> GetRoomTypes()
        {
            var roomTypes = await _context.RoomTypes
                .Select(rt => new RoomTypeResponseDto
                {
                    Id = rt.Id,
                    Name = rt.Name,
                    Capacity = rt.Capacity,
                    PricePerNight = rt.PricePerNight,
                    Description = rt.Description,
                    RoomCount = rt.Rooms.Count()
                })
                .OrderBy(rt => rt.Name)
                .ToListAsync();

            return Ok(roomTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomTypeResponseDto>> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .Where(rt => rt.Id == id)
                .Select(rt => new RoomTypeResponseDto
                {
                    Id = rt.Id,
                    Name = rt.Name,
                    Capacity = rt.Capacity,
                    PricePerNight = rt.PricePerNight,
                    Description = rt.Description,
                    RoomCount = rt.Rooms.Count()
                })
                .FirstOrDefaultAsync();

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            return Ok(roomType);
        }

        [HttpPost]
        public async Task<ActionResult<RoomTypeResponseDto>> CreateRoomType(
        RoomTypeCreateUpdateDto dto)
        {
            bool nameExists = await _context.RoomTypes
                .AnyAsync(rt => rt.Name == dto.Name);

            if (nameExists)
                return Conflict("Ilyen nevű szobatípus már létezik.");

            var roomType = new RoomType
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                Description = dto.Description
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();

            var response = new RoomTypeResponseDto
            {
                Id = roomType.Id,
                Name = roomType.Name,
                Capacity = roomType.Capacity,
                PricePerNight = roomType.PricePerNight,
                Description = roomType.Description,
                RoomCount = 0
            };

            return CreatedAtAction(
                nameof(GetRoomType),
                new { id = roomType.Id },
                response);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(
        int id, RoomTypeCreateUpdateDto dto)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            bool nameExists = await _context.RoomTypes
                .AnyAsync(rt => rt.Name == dto.Name && rt.Id != id);

            if (nameExists)
                return Conflict("Ilyen nevű szobatípus már létezik.");

            roomType.Name = dto.Name;
            roomType.Capacity = dto.Capacity;
            roomType.PricePerNight = dto.PricePerNight;
            roomType.Description = dto.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .Include(rt => rt.Rooms)
                .FirstOrDefaultAsync(rt => rt.Id == id);

            if (roomType == null)
                return NotFound("A keresett szobatípus nem található.");

            if (roomType.Rooms.Any())
                return Conflict("A szobatípus nem törölhető, mert szobák tartoznak hozzá.");

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}