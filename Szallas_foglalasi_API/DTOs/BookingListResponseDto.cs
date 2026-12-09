namespace Szallas_foglalasi_API.DTOs
{
    public class BookingListResponseDto
    {
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<BookingResponseDto> Bookings { get; set; } = new();
    }
}