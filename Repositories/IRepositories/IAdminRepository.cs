using CafeAPI.Models;

namespace CafeAPI.Repositories.IRepositories
{
    public interface IAdminRepository
    {
        Task<List<Admin>> GetAllAsync();
        Task<Admin?> GetByIdAsync(int id);
        Task AddAsync(Admin admin);
        void Update(Admin admin);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
