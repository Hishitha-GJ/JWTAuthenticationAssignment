using JWTAuthenticationAssign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JWTAuthenticationAssign.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly ProductContext _context;
        private readonly IConfiguration _configuration;

        public TokenController(ProductContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // POST: api/token
        [HttpPost]
        public IActionResult GenerateToken([FromBody] LoginModel model)
        {
            // 1. Check if user exists in DB
            var user = _context.Users.SingleOrDefault(u => u.UserName == model.Username && u.Password == model.Password && u.Role == model.Role);

            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }

            // 2. Create user claims (include role)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role) // Role = "Admin" or "User"
            };

            // 3. Create signing key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Create the token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            // 5. Return the token
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }

    // Login request model
    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // Optional, if you want to include role in the login model

    }
}
