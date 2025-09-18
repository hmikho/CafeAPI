using CafeAPI.DTOs;
using CafeAPI.DTOs.AdminDTOs;
using CafeAPI.Models;
using CafeAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CafeAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;
        private readonly IConfiguration _config;

        public AdminController(IAdminService service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AdminDTO>> Register(CreateAdminDTO dto)
        {
            var admin = await _service.RegisterAsync(dto.Username, dto.Password);

            return Ok(new AdminDTO
            {
                Id = admin.Id,
                Username = admin.Username
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login(AdminLoginDTO dto)
        {
            var admin = await _service.AuthenticateAsync(dto.Username, dto.Password);
            if (admin == null)
                return Unauthorized("Fel användarnamn eller lösenord");

            // Skapa JWT-token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, admin.Username),
                    new Claim("AdminId", admin.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwt = tokenHandler.WriteToken(token);

            return Ok(jwt);
        }
    }
}
