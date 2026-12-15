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

        [HttpGet]
        public async Task<ActionResult<BookingListResponseDto>> GetBookings(
        int? guestId,
        string? status,
        DateTime? fromDate,
        DateTime? toDate,
        int page = 1,
        int pageSize = 10,
        string? sortBy = "createdAt",
        string? sortDirection = "desc")
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
            {
                return BadRequest("Érvénytelen lapozási paraméterek.");
            }

            if (fromDate.HasValue && toDate.HasValue &&
                fromDate.Value.Date > toDate.Value.Date)
            {
                return BadRequest("A kezdő dátum nem lehet későbbi a záró dátumnál.");
            }

            var query = _context.Bookings.AsQueryable();

            if (guestId.HasValue)
            {
                query = query.Where(b => b.GuestId == guestId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(b => b.Status.Trim().ToLower() == status.Trim().ToLower());
            }

            if (fromDate.HasValue)
            {
                query = query.Where(b => b.CheckIn >= fromDate.Value.Date);
            }

            if (toDate.HasValue)
            {
                query = query.Where(b => b.CheckIn <= toDate.Value.Date);
            }

            int totalCount = await query.CountAsync();

            bool descending = sortDirection?.ToLower() != "asc";

            query = (sortBy?.ToLower()) switch
            {
                "checkin" => descending
                    ? query.OrderByDescending(b => b.CheckIn)
                    : query.OrderBy(b => b.CheckIn),

                "checkout" => descending
                    ? query.OrderByDescending(b => b.CheckOut)
                    : query.OrderBy(b => b.CheckOut),

                "totalprice" => descending
                ? query.OrderByDescending(b => (double)b.TotalPrice)
                : query.OrderBy(b => (double)b.TotalPrice),

                "createdat" or null or "" => descending
                    ? query.OrderByDescending(b => b.CreatedAt)
                    : query.OrderBy(b => b.CreatedAt),

                _ => query.OrderByDescending(b => b.CreatedAt)
            };

            var bookings = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    GuestId = b.GuestId,
                    RoomId = b.RoomId,
                    CheckIn = b.CheckIn,
                    CheckOut = b.CheckOut,
                    NumberOfGuests = b.NumberOfGuests,
                    Status = b.Status,
                    TotalPrice = b.TotalPrice,
                    CreatedAt = b.CreatedAt
                })
                .ToListAsync();

            return Ok(new BookingListResponseDto
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Bookings = bookings

            });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateBookingStatus(
    int id, BookingStatusUpdateDto dto)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound("A foglalás nem található.");
            }

            string currentStatus = booking.Status;
            string newStatus = dto.Status;

            bool isValidTransition = currentStatus switch
            {
                "Függő" => newStatus == "Megerősített" ||
                           newStatus == "Lemondott",

                "Megerősített" => newStatus == "Bejelentkezett" ||
                                  newStatus == "Lemondott",

                "Bejelentkezett" => newStatus == "Kijelentkezett",

                _ => false
            };

            if (!isValidTransition)
            {
                return BadRequest(
                    $"Érvénytelen állapotátmenet: {currentStatus} -> {newStatus}.");
            }

            if (newStatus == "Lemondott" &&
                DateTime.UtcNow.Date >= booking.CheckIn.Date)
            {
                return BadRequest(
                    "A foglalás lemondása csak az érkezés napja előtt lehetséges.");
            }

            booking.Status = newStatus;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "A foglalás állapota sikeresen módosult.",
                booking.Id,
                booking.Status
            });
        }

        


        [HttpPut("{id}")]
        public async Task<ActionResult<BookingResponseDto>> UpdateBooking(
    int id, BookingUpdateDto dto)
        {
            if (dto.CheckOut.Date <= dto.CheckIn.Date)
            {
                return BadRequest("A távozás dátumának későbbinek kell lennie az érkezés dátumánál.");
            }

            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound("A foglalás nem található.");
            }

            if (booking.Status == "Bejelentkezett" ||
                booking.Status == "Kijelentkezett" ||
                booking.Status == "Lemondott")
            {
                return BadRequest("Ez a foglalás már nem módosítható.");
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
                b.Id != id &&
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

            booking.GuestId = dto.GuestId;
            booking.RoomId = dto.RoomId;
            booking.CheckIn = dto.CheckIn.Date;
            booking.CheckOut = dto.CheckOut.Date;
            booking.NumberOfGuests = dto.NumberOfGuests;
            booking.TotalPrice = totalPrice;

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

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Review)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound("A foglalás nem található.");

            if (booking.Review != null)
                return Conflict("Értékeléssel rendelkező foglalás nem törölhető.");

            if (booking.Status != "Függő" && booking.Status != "Lemondott")
                return BadRequest("Csak függő vagy lemondott foglalás törölhető.");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return NoContent();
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