using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.DTOs
{
    public class GuestCreateUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
    }
}