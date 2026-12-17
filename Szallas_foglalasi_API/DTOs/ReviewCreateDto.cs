using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.DTOs
{
    public class ReviewCreateDto
    {
        [Required]
        public int BookingId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comment { get; set; }
    }
}