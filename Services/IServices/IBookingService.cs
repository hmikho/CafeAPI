using CafeAPI.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Services
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(
            int tableId,
            string name,
            string phone,
            int guests,
            DateTime startUtc
        );

        Task<List<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<Booking> UpdateBookingAsync(Booking booking);
        Task DeleteBookingAsync(int id);
        
        Task<List<Table>> GetAvailableTablesAsync(DateTime date, int guests);
    }

}