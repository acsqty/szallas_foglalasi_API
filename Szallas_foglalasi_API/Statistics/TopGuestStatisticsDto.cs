
namespace Szallas_foglalasi_API.Statistics
{
    public class TopGuestStatisticsDto
    {
        public int GuestId { get; set; }

        public string GuestName { get; set; } = string.Empty;

        public int BookingCount { get; set; }

        public decimal TotalSpent { get; set; }
    }
}
