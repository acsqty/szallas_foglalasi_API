using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Data;
using Szallas_foglalasi_API.DTOs;
using Szallas_foglalasi_API.Models;

namespace Szallas_foglalasi_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReviewsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviews()
        {
            var reviews = await _context.Reviews
                .Select(r => new ReviewResponseDto
                {
                    Id = r.Id,
                    BookingId = r.BookingId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return Ok(reviews);
        }

        [HttpPost]
        public async Task<ActionResult<ReviewResponseDto>> CreateReview(
    ReviewCreateDto dto)
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == dto.BookingId);

            if (booking == null)
            {
                return NotFound("A foglalás nem található.");
            }

            if (booking.Status != "Kijelentkezett")
            {
                return BadRequest(
                    "Értékelést csak kijelentkezett foglaláshoz lehet létrehozni.");
            }

            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.BookingId == dto.BookingId);

            if (alreadyReviewed)
            {
                return Conflict("Ehhez a foglaláshoz már tartozik értékelés.");
            }

            var review = new Review
            {
                BookingId = dto.BookingId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var response = new ReviewResponseDto
            {
                Id = review.Id,
                BookingId = review.BookingId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return StatusCode(StatusCodes.Status201Created, response);
        }
    }
}