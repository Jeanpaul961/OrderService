using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;

namespace OrderService.Business.Services
{
    public class AuthService
    {
        private readonly IConfiguration _config;
        private readonly ILoginRepository _repo;

        public AuthService(IConfiguration config, ILoginRepository repo)
        {
            _config = config;
            _repo = repo;
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);
            if (user == null || !user.IsActive || user.IsDeleted)
                throw new Exception("Invalid username or password");

            // Verify password
            bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

            Console.WriteLine($"EnteredPassword={password}");
            Console.WriteLine($"StoredHash={user.PasswordHash}");
            Console.WriteLine($"IsValid={valid}");

            if (!valid)
                throw new Exception("Invalid username or password");

            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(Login user)
        {
            var claims = new[]
            {
                // use custom claim types so we know exactly what Gateway sees
                new Claim("username", user.Username),
                new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiryMinutes = double.TryParse(_config["Jwt:ExpiryMinutes"], out var minutes) ? minutes : 60;

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
