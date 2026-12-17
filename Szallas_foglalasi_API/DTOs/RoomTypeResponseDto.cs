namespace Szallas_foglalasi_API.DTOs
{
    public class RoomTypeResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
        public int RoomCount { get; set; }
    }
}