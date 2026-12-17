
namespace Szallas_foglalasi_API.Statistics
{
    public class RoomTypeOccupancyDto
    {
        public int RoomTypeId { get; set; }

        public string RoomTypeName { get; set; } = string.Empty;

        public int TotalRooms { get; set; }

        public int BookedRooms { get; set; }

        public double OccupancyPercentage { get; set; }
    }
}
