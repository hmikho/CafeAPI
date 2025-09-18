using CafeAPI.Data;
using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;    

namespace CafeAPI.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking?> GetByIdAsync(int id) =>
            await _context.Bookings.Include(b => b.TableId)
                                   .Include(b => b.CustomerId)
                                   .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<List<Booking>> GetAllAsync() =>
            await _context.Bookings.Include(b => b.CustomerId)
                                   .Include(b => b.TableId)
                                   .ToListAsync();

        public async Task AddAsync(Booking booking) =>
            await _context.Bookings.AddAsync(booking);

        public async Task SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        public async Task<bool> TableHasConflictAsync(int tableId, DateTime startTime, DateTime endTime)
        {
            return await _context.Bookings.AnyAsync(b =>
                b.TableId == tableId && 
                startTime < b.EndTimeUtc &&
                b.StartTimeUtc < endTime);
        }

    }
}
