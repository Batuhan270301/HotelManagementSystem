
using Microsoft.AspNetCore.Mvc;
using HotelManagement.API.Data;
using HotelManagement.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HotelManagement.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            AppDbContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Misafir kayıt
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest newGuest)
        {
            var existingGuest = await _context.Guests
                .AnyAsync(g => g.Username == newGuest.Username);

            var existingStaff = await _context.Staffs
                .AnyAsync(s => s.Username == newGuest.Username);

            if (existingGuest || existingStaff)
            {
                return BadRequest("Bu kullanıcı adı zaten kullanılıyor.");
            }

            var passwordService = new PasswordService();

            var guest = new Guest
            {
                FullName = newGuest.FullName,
                RoomNumber = newGuest.RoomNumber,
                Username = newGuest.Username,
                PasswordHash = passwordService.HashPassword(newGuest.Password)
            };

            _context.Guests.Add(guest);
            await _context.SaveChangesAsync();

            return Ok("Misafir kaydı başarıyla oluşturuldu.");
        }

        // Misafir veya personel giriş
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest login)
        {
            var guest = await _context.Guests
                .FirstOrDefaultAsync(g => g.Username == login.Username);

            string role;
            int userId;
            string fullName;
            bool passwordCorrect;

            if (guest != null)
            {
                var passwordService = new PasswordService();

                passwordCorrect = passwordService.VerifyPassword(
                    login.Password, guest.PasswordHash);

                role = "Guest";
                userId = guest.Id;
                fullName = guest.FullName;
            }
            else
            {
                var staff = await _context.Staffs
                    .FirstOrDefaultAsync(s => s.Username == login.Username);

                if (staff == null)
                {
                    return BadRequest("Kullanıcı adı veya şifre hatalı.");
                }

                passwordCorrect = BCrypt.Net.BCrypt.Verify(
                    login.Password, staff.PasswordHash);

                role = "Staff";
                userId = staff.Id;
                fullName = staff.FullName;
            }

            if (!passwordCorrect)
            {
                return BadRequest("Kullanıcı adı veya şifre hatalı.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, login.Username),
                new Claim(ClaimTypes.Role, role)
            };

            var jwtKey = _configuration["Jwt:Key"]!;

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            var tokenString =
                new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new
            {
                message = "Giriş başarılı. Hoş geldin " + fullName,
                token = tokenString,
                expiresAt = token.ValidTo,
                role = role
            });
        }
    }
}
