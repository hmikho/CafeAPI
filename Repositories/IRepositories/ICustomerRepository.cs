using CafeAPI.Models;

namespace CafeAPI.Repositories.IRepositories
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);
        void Update(Customer customer);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
