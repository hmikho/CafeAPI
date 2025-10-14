using CafeAPI.Data;
using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using CafeAPI.Services;
using CafeAPI.DTOs;

namespace CafeAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        private readonly AppDbContext _context;

        public BookingService(IBookingRepository repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<Booking> CreateBookingAsync(int tableId, string name, string phone, int guests, DateTime startUtc)
        {
            var table = await _context.Tables.FindAsync(tableId);
            if (table == null)
                throw new Exception("Bordet är inte tillgängligt");

            if (guests > table.Capacity)
                throw new Exception("Antalet gäster överstiger bordets kapacitet");

            var endUtc = startUtc.AddHours(2);

            var conflict = await _repo.TableHasConflictAsync(tableId, startUtc, endUtc);
            if (conflict)
                throw new Exception("Bordet är redan bokat för den valda tiden");

            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
            if (customer == null)
            {
                customer = new Customer { Name = name, PhoneNumber = phone };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }

            var booking = new Booking
            {
                TableId = tableId,
                CustomerId = customer.Id,
                Guests = guests,
                StartTimeUtc = startUtc,
                EndTimeUtc = endUtc
            };

            await _repo.AddAsync(booking);
            await _repo.SaveChangesAsync();

            return booking;
        }

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Table)
                .Include(b => b.Customer)
                .Select(b => new Booking
                {
                    Id = b.Id,
                    TableId = b.TableId,
                    Customer = b.Customer,
                    PhoneNumber = b.Customer.PhoneNumber,
                    Guests = b.Guests,
                    StartTimeUtc = b.StartTimeUtc,
                    EndTimeUtc = b.EndTimeUtc
                })
                .ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Table)
                .Include(b => b.Customer)
                .Where(b => b.Id == id)
                .Select(b => new Booking
                {
                    Id = b.Id,
                    TableId = b.TableId,
                    Customer = b.Customer,
                    PhoneNumber = b.Customer.PhoneNumber,
                    Guests = b.Guests,
                    StartTimeUtc = b.StartTimeUtc,
                    EndTimeUtc = b.EndTimeUtc
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Booking> UpdateBookingAsync(Booking booking)
        {
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task DeleteBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Table>> GetAvailableTablesAsync(DateTime desiredStartUtc, int guests)
        {
            var allTables = await _context.Tables
                .Include(t => t.Bookings)
                .ToListAsync();

            var availableTables = allTables
                .Where(t => t.Capacity >= guests && IsTableAvailable(t, desiredStartUtc))
                .ToList();

            return availableTables;
        }

        private bool IsTableAvailable(Table table, DateTime desiredStartUtc)
        {
            return !table.Bookings.Any(b =>
                desiredStartUtc < b.StartTimeUtc.AddHours(-2) &&
                desiredStartUtc < b.StartTimeUtc.AddHours(2) 
            );
        }
    }
}
