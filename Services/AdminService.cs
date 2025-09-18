using CafeAPI.Models;
using CafeAPI.Repositories.IRepositories;
using BCrypt.Net;

namespace CafeAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repo;

        public AdminService(IAdminRepository repo)
        {
            _repo = repo;
        }

        public async Task<Admin> RegisterAsync(string username, string password)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var admin = new Admin
            {
                Username = username,
                PasswordHash = passwordHash
            };

            await _repo.AddAsync(admin);
            await _repo.SaveChangesAsync();

            return admin;
        }

        public async Task<Admin?> AuthenticateAsync(string username, string password)
        {
            var admins = await _repo.GetAllAsync();
            var admin = admins.FirstOrDefault(a => a.Username == username);

            if (admin == null) return null;

            bool valid = BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash);
            return valid ? admin : null;
        }

        public async Task<List<Admin>> GetAllAdminsAsync() =>
            await _repo.GetAllAsync();
    }
}
