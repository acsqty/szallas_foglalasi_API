
using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.Models
{
    public class Guest
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
