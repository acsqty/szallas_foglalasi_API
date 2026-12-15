
using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int GuestId { get; set; }

        public Guest Guest { get; set; } = null!;

        [Required]
        public int RoomId { get; set; }

        public Room Room { get; set; } = null!;

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Required]
        [Range(1, 10)]
        public int NumberOfGuests { get; set; }

        [Required]
        [RegularExpression("^(Függő|Megerősített|Bejelentkezett|Kijelentkezett|Lemondott)$")]
        public string Status { get; set; } = "Függő";

        [Required]
        [Range(typeof(decimal), "0", "999999999")]
        public decimal TotalPrice { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Review? Review { get; set; }
    }
}
