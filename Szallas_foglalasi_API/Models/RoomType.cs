
using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.Models;

public class RoomType
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Capacity { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal PricePerNight { get; set; }

    public string? Description { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
