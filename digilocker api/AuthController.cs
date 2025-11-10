using DigiLockerAPI.Data;
using DigiLockerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace DigiLockerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginUser)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Email == loginUser.Email && u.Password == loginUser.Password && u.UserType == loginUser.UserType);

            if (user == null)
                return Unauthorized("Invalid credentials");

            return Ok(new { message = "Login successful", user });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User newUser)
        {
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return Ok(new { message = "User registered successfully" });
        }
    }
}
