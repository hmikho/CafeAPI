using CafeAPI.Models;

namespace CafeAPI.Services
{
    public interface IAdminService
    {
        Task<Admin> RegisterAsync(string username, string password);
        Task<Admin?> AuthenticateAsync(string username, string password);
        Task<List<Admin>> GetAllAdminsAsync();
    }
}
