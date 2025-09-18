using CafeAPI.Services.IServices;
using CafeAPI.DTOs.TableDTOs;
using CafeAPI.Models;
using CafeAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CafeBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TableController : ControllerBase
    {
        private readonly ITableService _service;

        public TableController(ITableService service)
        {
            _service = service;
        }

        // GET: api/tables
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TableDTO>>> GetTables()
        {
            var tables = await _service.GetAllTablesAsync();
            return Ok(tables.Select(t => new TableDTO
            {
                Id = t.Id,
                TableNumber = t.TableNumber,
                Capacity = t.Capacity
            }));
        }

        // GET: api/tables/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TableDTO>> GetTable(int id)
        {
            var table = await _service.GetTableByIdAsync(id);
            if (table == null) return NotFound();

            return Ok(new TableDTO
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                Capacity = table.Capacity
            });
        }

        // POST: api/tables
        [HttpPost]
        public async Task<ActionResult<TableDTO>> CreateTable(CreateTableDTO dto)
        {
            var table = new Table
            {
                TableNumber = dto.TableNumber,
                Capacity = dto.Capacity
            };

            await _service.CreateTableAsync(table);

            return CreatedAtAction(nameof(GetTable), new { id = table.Id }, new TableDTO
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                Capacity = table.Capacity
            });
        }

        // PUT: api/tables/5
        [HttpPut("{id}")]
        public async Task<ActionResult<TableDTO>> UpdateTable(int id, UpdateTableDTO dto)
        {
            var table = await _service.GetTableByIdAsync(id);
            if (table == null) return NotFound();

            table.TableNumber = dto.TableNumber;
            table.Capacity = dto.Capacity;

            await _service.UpdateTableAsync(table);

            return Ok(new TableDTO
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                Capacity = table.Capacity
            });
        }

        // DELETE: api/tables/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            await _service.DeleteTableAsync(id);
            return NoContent();
        }
    }
}


