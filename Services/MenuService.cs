using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using CafeAPI.Services.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Services
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository _repo;

        public MenuService(IMenuRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Menu>> GetAllMenuAsync()=>
            await _repo.GetAllAsync();

        public async Task<Menu?> GetMenuByIdAsync(int id) =>
            await _repo.GetByIdAsync(id);

        public async Task<Menu> CreateMenuAsync(Menu menu)
        {
            await _repo.AddAsync(menu);
            return menu;
        }

        public async Task<Menu> UpdateMenuAsync(Menu menu)
        {
            await _repo.UpdateAsync(menu);
            return menu;
        }

        public async Task DeleteMenuAsync(int id)
        {
            var menu = await _repo.GetByIdAsync(id);
            if (menu != null)
            {
                await _repo.DeleteAsync(menu);
            }
        }
        Task IMenuService.CreateMenuAsync(Menu menu)
        {
            return CreateMenuAsync(menu);
        }
    }
}





