using CafeAPI.Models;

namespace CafeAPI.Services.IServices
{
    public interface IMenuService
    {
        Task<List<Menu>> GetAllMenuAsync();
        Task<Menu?> GetMenuByIdAsync(int id);
        Task<Menu> UpdateMenuAsync(Menu menu);
        Task DeleteMenuAsync(int id);
        Task CreateMenuAsync(Menu menu);
    }
}
