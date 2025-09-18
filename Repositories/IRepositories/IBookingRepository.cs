using CafeAPI.Models;

namespace CafeAPI.Repositories.IRepositories
{
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(int id);
        Task<List<Booking>> GetAllAsync();
        Task AddAsync(Booking booking);
        Task SaveChangesAsync();
        Task<bool> TableHasConflictAsync(int tableId, DateTime startTime, DateTime endTime);
    }
}
