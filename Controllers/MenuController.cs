using CafeAPI.DTOs.MenuDTOS;
using CafeAPI.Models;
using CafeAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CafeBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly IMenuService _service;

        public MenuController(IMenuService service)
        {
            _service = service;
        }

        // GET: api/menu
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuDTO>>> GetMenus()
        {
            var menus = await _service.GetAllMenuAsync();
            return Ok(menus.Select(m => new MenuDTO
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                IsPopular = m.IsPopular,
                ImageUrl = m.ImageUrl
            }));
        }


        // GET: api/menu/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MenuDTO>> GetMenu(int id)
        {
            var menu = await _service.GetMenuByIdAsync(id);
            if (menu == null) return NotFound();

            return Ok(new MenuDTO
            {
                Id = menu.Id,
                Name = menu.Name,
                Description = menu.Description,
                Price = menu.Price,
                IsPopular = menu.IsPopular,
                ImageUrl = menu.ImageUrl
            });
        }

        // POST: api/menu
        [HttpPost]
        public async Task<ActionResult<MenuDTO>> CreateMenu(CreateMenuDTO dto)
        {
            var menu = new Menu
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                IsPopular = dto.IsPopular,
                ImageUrl = dto.ImageUrl
            };

            await _service.CreateMenuAsync(menu);

            return CreatedAtAction(nameof(GetMenu), new { id = menu.Id }, new MenuDTO
            {
                Id = menu.Id,
                Name = menu.Name,
                Description = menu.Description,
                Price = menu.Price,
                IsPopular = menu.IsPopular,
                ImageUrl = menu.ImageUrl
            });
        }


        // PUT: api/menu/5
        [HttpPut("{id}")]
        public async Task<ActionResult<MenuDTO>> UpdateMenu(int id, UpdateMenuDTO dto)
        {
            var menu = await _service.GetMenuByIdAsync(id);
            if (menu == null) return NotFound();

            menu.Name = dto.Name;
            menu.Description = dto.Description;
            menu.Price = dto.Price;
            menu.IsPopular = dto.IsPopular;
            menu.ImageUrl = dto.ImageUrl;

            await _service.UpdateMenuAsync(menu);

            return Ok(new MenuDTO
            {
                Id = menu.Id,
                Name = menu.Name,
                Description = menu.Description,
                Price = menu.Price,
                IsPopular = menu.IsPopular,
                ImageUrl = menu.ImageUrl
            });
        }

        // DELETE: api/menu/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenu(int id)
        {
            await _service.DeleteMenuAsync(id);
            return NoContent();
        }
    }
}







