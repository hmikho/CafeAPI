using CafeAPI.Services;
using CafeAPI.DTOs.BookingDTOs;
using CafeAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CafeAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        // GET: api/bookings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingDTO>>> GetBookings()
        {
            var bookings = await _service.GetAllBookingsAsync();

            var result = bookings.Select(b => new BookingDTO
            {
                Id = b.Id,
                TableId = b.TableId,
                CustomerName = b.Customer.Name,
                PhoneNumber = b.Customer.PhoneNumber,
                Guests = b.Guests,
                StartTimeUtc = b.StartTimeUtc,
                EndTimeUtc = b.EndTimeUtc
            });

            return Ok(result);
        }

        // GET: api/bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDTO>> GetBooking(int id)
        {
            var booking = await _service.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            var dto = new BookingDTO
            {
                Id = booking.Id,
                TableId = booking.TableId,
                CustomerName = booking.Customer.Name,
                PhoneNumber = booking.Customer.PhoneNumber,
                Guests = booking.Guests,
                StartTimeUtc = booking.StartTimeUtc,
                EndTimeUtc = booking.EndTimeUtc
            };

            return Ok(dto);
        }

        // POST: api/bookings
        [HttpPost]
        public async Task<ActionResult<BookingDTO>> CreateBooking(CreateBookingDTO dto)
        {
            try
            {
                var booking = await _service.CreateBookingAsync(
                    dto.TableId,
                    dto.Name,
                    dto.Phone,
                    dto.Guests,
                    dto.StartTimeUtc
                );

                var result = new BookingDTO
                {
                    Id = booking.Id,
                    TableId = booking.TableId,
                    CustomerName = booking.Customer.Name,
                    PhoneNumber = booking.Customer.PhoneNumber,
                    Guests = booking.Guests,
                    StartTimeUtc = booking.StartTimeUtc,
                    EndTimeUtc = booking.EndTimeUtc
                };

                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<Table>>> GetAvailableTables(DateTime date, int guests)
        {
            var tables = await _service.GetAvailableTablesAsync(date, guests);
            return Ok(tables);
        }

        // PUT: api/bookings/5
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingDTO>> UpdateBooking(int id, UpdateBookingDTO dto)
        {
            var booking = await _service.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            // Uppdatera bokningen
            booking.Guests = dto.Guests;
            booking.StartTimeUtc = dto.StartTimeUtc;
            booking.EndTimeUtc = dto.EndTimeUtc;

            await _service.UpdateBookingAsync(booking);

            var result = new BookingDTO
            {
                Id = booking.Id,
                TableId = booking.TableId,
                CustomerName = booking.Customer.Name,
                PhoneNumber = booking.Customer.PhoneNumber,
                Guests = booking.Guests,
                StartTimeUtc = booking.StartTimeUtc,
                EndTimeUtc = booking.EndTimeUtc
            };

            return Ok(result);
        }

        // DELETE: api/bookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _service.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            await _service.DeleteBookingAsync(id);
            return NoContent();
        }
    }
}
