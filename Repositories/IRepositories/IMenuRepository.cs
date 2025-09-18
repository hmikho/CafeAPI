using CafeAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Repositories.IRepositories
{
    public interface IMenuRepository
    {
        Task<List<Menu>> GetAllAsync();
        Task<Menu?> GetByIdAsync(int id);
        Task AddAsync(Menu menu);
        Task UpdateAsync(Menu menu);
        Task DeleteAsync(Menu menu);
    }
}
