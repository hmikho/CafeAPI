namespace CafeAPI.DTOs.BookingDTOs
{
    public class UpdateBookingDTO
    {
        public int Guests { get; set; }
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
    }
}
