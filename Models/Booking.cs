using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CafeAPI.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        
        public int TableId { get; set; }
        public Table? Table { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }

        public int Guests { get; set; }
        public string PhoneNumber { get; internal set; }
    }
}
