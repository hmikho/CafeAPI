namespace CafeAPI.DTOs.BookingDTOs
{
    public class CreateBookingDTO
    {
        public int TableId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int Guests { get; set; }
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
    }
}
