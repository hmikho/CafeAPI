using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using CafeAPI.Services.IServices; 
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CafeAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            await _repo.AddAsync(customer);
            await _repo.SaveChangesAsync();
            return customer;
        }

        public async Task UpdateCustomerAsync(Customer customer)
        {
            _repo.Update(customer);
            await _repo.SaveChangesAsync();
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            await _repo.DeleteAsync(id);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}