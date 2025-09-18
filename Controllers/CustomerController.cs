using CafeAPI.DTOs.CustomerDTOs;
using CafeAPI.Models;
using CafeAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace CafeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        // GET: api/customer
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll()
        {
            var customers = await _service.GetAllCustomersAsync();

            var result = customers.Select(c => new CustomerDTO
            {
                Id = c.Id,
                Name = c.Name,
                PhoneNumber = c.PhoneNumber
            });

            return Ok(result);
        }

        // GET: api/customer/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDTO>> GetById(int id)
        {
            var customer = await _service.GetCustomerByIdAsync(id);
            if (customer == null) return NotFound();

            return Ok(new CustomerDTO
            {
                Id = customer.Id,
                Name = customer.Name,
                PhoneNumber = customer.PhoneNumber
            });
        }

        // POST: api/customer
        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create(CreateCustomerDTO dto)
        {
            var customer = new Customer
            {
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber
            };

            var created = await _service.CreateCustomerAsync(customer);

            var result = new CustomerDTO
            {
                Id = created.Id,
                Name = created.Name,
                PhoneNumber = created.PhoneNumber
            };

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, result);
        }

        // PUT: api/customer/5
        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerDTO>> Update(int id, UpdateCustomerDTO dto)
        {
            var existing = await _service.GetCustomerByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Name = dto.Name;
            existing.PhoneNumber = dto.PhoneNumber;

            await _service.UpdateCustomerAsync(existing); 

            return Ok(new CustomerDTO
            {
                Id = existing.Id,         
                Name = existing.Name,         
                PhoneNumber = existing.PhoneNumber 
            });
        }

        // DELETE: api/customer/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetCustomerByIdAsync(id);
            if (existing == null) return NotFound();

            await _service.DeleteCustomerAsync(id);
            return NoContent();
        }
    }
}
