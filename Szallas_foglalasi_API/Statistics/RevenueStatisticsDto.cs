
namespace Szallas_foglalasi_API.Statistics
{
    public class RevenueStatisticsDto
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public int BookingCount { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}
