
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.Statistics;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StatisticsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("room-type-occupancy")]
        public async Task<ActionResult<IEnumerable<RoomTypeOccupancyDto>>> GetRoomTypeOccupancy()
        {
            var statistics = await _context.RoomTypes
                .Select(rt => new RoomTypeOccupancyDto
                {
                    RoomTypeId = rt.Id,
                    RoomTypeName = rt.Name,

                    TotalRooms = rt.Rooms.Count(),

                    BookedRooms = rt.Rooms.Count(r =>
                        r.Bookings.Any(b =>
                            b.Status != "Lemondott" &&
                            b.CheckIn <= DateTime.UtcNow &&
                            b.CheckOut > DateTime.UtcNow)),

                    OccupancyPercentage = rt.Rooms.Count() == 0
                        ? 0
                        : (double)rt.Rooms.Count(r =>
                            r.Bookings.Any(b =>
                                b.Status != "Lemondott" &&
                                b.CheckIn <= DateTime.UtcNow &&
                                b.CheckOut > DateTime.UtcNow))
                            / rt.Rooms.Count() * 100
                })
                .ToListAsync();

            return Ok(statistics);
        }


        [HttpGet("revenue")]
        public async Task<ActionResult<IEnumerable<RevenueStatisticsDto>>> GetRevenue(
            DateTime fromDate,
            DateTime toDate)
        {
            if (toDate.Date < fromDate.Date)
            {
                return BadRequest("A záró dátum nem lehet korábbi a kezdő dátumnál.");
            }

            var statistics = await _context.Bookings
                .Where(b =>
                    b.Status != "Lemondott" &&
                    b.CheckIn >= fromDate.Date &&
                    b.CheckIn <= toDate.Date)
                .GroupBy(b => new
                {
                    b.CheckIn.Year,
                    b.CheckIn.Month
                })
                .Select(g => new RevenueStatisticsDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    BookingCount = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalPrice)
                })
                .OrderBy(s => s.Year)
                .ThenBy(s => s.Month)
                .ToListAsync();

            return Ok(statistics);
        }



        [HttpGet("room-reviews")]
        public async Task<ActionResult<IEnumerable<RoomReviewStatisticsDto>>> GetRoomReviewStatistics()
        {
            var statistics = await _context.Rooms
                .Select(room => new RoomReviewStatisticsDto
                {
                    RoomId = room.Id,
                    RoomNumber = room.Number,

                    AverageRating = _context.Reviews
                        .Where(review => review.Booking.RoomId == room.Id)
                        .Select(review => (double?)review.Rating)
                        .Average() ?? 0,

                    ReviewCount = _context.Reviews
                        .Count(review => review.Booking.RoomId == room.Id)
                })
                .OrderBy(room => room.RoomNumber)
                .ToListAsync();

            return Ok(statistics);
        }

        [HttpGet("top-guests")]
        public async Task<ActionResult<IEnumerable<TopGuestStatisticsDto>>> GetTopGuests()
        {
            var statistics = await _context.Bookings
                .Where(b => b.Status != "Lemondott")
                .GroupBy(b => new
                {
                    b.GuestId,
                    GuestName = b.Guest.Name
                })
                .Select(g => new
                {
                    GuestId = g.Key.GuestId,
                    GuestName = g.Key.GuestName,
                    BookingCount = g.Count(),
                    TotalSpent = g.Sum(b => (double)b.TotalPrice)
                })
                .OrderByDescending(g => g.BookingCount)
                .ThenByDescending(g => g.TotalSpent)
                .ToListAsync();

            var result = statistics.Select(g => new TopGuestStatisticsDto
            {
                GuestId = g.GuestId,
                GuestName = g.GuestName,
                BookingCount = g.BookingCount,
                TotalSpent = (decimal)g.TotalSpent
            }).ToList();

            return Ok(result);
        }


    }
}
