using System.ComponentModel.DataAnnotations;

namespace Szallas_foglalasi_API.DTOs
{
    public class BookingStatusUpdateDto
    {
        [Required]
        [RegularExpression("^(Függő|Megerősített|Bejelentkezett|Kijelentkezett|Lemondott)$")]
        public string Status { get; set; } = string.Empty;
    }
}