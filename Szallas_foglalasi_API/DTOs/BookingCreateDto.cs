using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.DTOs
{
    public class BookingCreateDto
    {
        [Required]
        public int GuestId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Required]
        [Range(1, 10)]
        public int NumberOfGuests { get; set; }
    }
}