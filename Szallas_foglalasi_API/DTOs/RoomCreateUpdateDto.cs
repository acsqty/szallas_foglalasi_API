using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.DTOs
{
    public class RoomCreateUpdateDto
    {
        [Required]
        [Range(1, 9999)]
        public int Number { get; set; }

        [Required]
        [Range(-5, 100)]
        public int Floor { get; set; }

        [Required]
        public int RoomTypeId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}