using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace CafeAPI.Models
{
    public class Table
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public List<Booking> Bookings { get; set; }


    }
}
