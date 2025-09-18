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

        // ÄNDRING: Returtypen är nu 'Task<IEnumerable<Customer>>' för att matcha interfacet.
        // 'List<T>' är en typ av 'IEnumerable<T>', så detta fungerar utan att du behöver ändra logiken.
        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _repo.GetAllAsync();
        }

        // KORREKT: Denna metod matchade redan interfacet.
        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        // KORREKT: Denna metod matchade redan interfacet.
        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            await _repo.AddAsync(customer);
            await _repo.SaveChangesAsync();
            return customer;
        }

        // ÄNDRING: Returtypen är nu 'Task' och metoden returnerar inget värde, precis som i interfacet.
        // Detta löser felet från din allra första bild.
        public async Task UpdateCustomerAsync(Customer customer)
        {
            _repo.Update(customer);
            await _repo.SaveChangesAsync();
        }

        // ÄNDRING: Returtypen är nu 'Task<bool>' för att matcha interfacet.
        // Vi lägger till 'return true;' för att indikera att raderingen lyckades.
        public async Task<bool> DeleteCustomerAsync(int id)
        {
            await _repo.DeleteAsync(id);
            await _repo.SaveChangesAsync();
            return true;
        }
    }
}