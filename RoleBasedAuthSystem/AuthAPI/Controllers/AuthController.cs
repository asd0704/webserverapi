using Microsoft.AspNetCore.Mvc;
using AuthAPI.Data;
using AuthAPI.DTOs;
using AuthAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // 🔥 LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginDto login)
        {
            // 🔥 FIX: Safe comparison (case + trim)
            var user = _context.Users.FirstOrDefault(u =>
                u.Username.ToLower().Trim() == login.Username.ToLower().Trim() &&
                u.Password.Trim() == login.Password.Trim());

            if (user == null)
                return Unauthorized("Invalid credentials");

            if (!user.IsApproved)
                return Unauthorized("User not approved");

            var token = GenerateToken(user);

            return Ok(new { token });
        }

        // 🔥 REGISTER
        [HttpPost("register")]
        public IActionResult Register(User model)
        {
            if (_context.Users.Any(u => u.Username == model.Username))
                return BadRequest("User already exists");

            if (model.Role == "Admin")
                return BadRequest("Cannot register as Admin");

            var user = new User
            {
                Username = model.Username.Trim(),
                Password = model.Password.Trim(),
                Role = model.Role,
                IsApproved = false
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Registered. Wait for admin approval.");
        }

        [HttpGet("pending")]
        public IActionResult GetPendingUsers()
        {
            var users = _context.Users
                .Where(u => !u.IsApproved)
                .Select(u => new { u.Id, u.Username, u.Role })
                .ToList();

            return Ok(users);
        }

        [HttpPost("approve/{id}")]
        public IActionResult ApproveUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            user.IsApproved = true;
            _context.SaveChanges();

            return Ok("Approved");
        }

        [HttpPost("reject/{id}")]
        public IActionResult RejectUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            return Ok("Rejected");
        }

        private string GenerateToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}