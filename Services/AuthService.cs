using Evintify.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Evintify.Services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        public AuthService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        /// <summary>
        /// Hashes a raw password to save into your database.
        /// </summary>
        public string Hash(string rawPassword)
        {
            return BCrypt.Net.BCrypt.HashPassword(rawPassword);
        }

        /// <summary>
        /// Compares the login password against the hash saved in the database.
        /// </summary>
        public bool Verify(string rawPassword, string savedHash)
        {
            return BCrypt.Net.BCrypt.Verify(rawPassword, savedHash);
        }

        public string GenerateToken(User user)
        {
            // 1. Get the secret key from appsettings
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!));

            // 2. Create signing credentials using the key
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. Define the claims — this is the payload (who the user is)
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.id.ToString()),
        new Claim(ClaimTypes.Name, user.Name!),
        new Claim(ClaimTypes.Role, user.Role.ToString()),
        new Claim(ClaimTypes.Email, user.Email!)
    };

            // 4. Build the token
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!)),
                signingCredentials: credentials
            );

            // 5. Serialize it to a string and return
            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
