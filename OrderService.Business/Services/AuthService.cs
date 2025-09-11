using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;
using OrderService.Domain.Entities;
using OrderService.Domain.Repositories;



namespace OrderService.Business.Services;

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

        // 👇 Add this debug line before returning
        bool valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);

        // TEMPORARY LOGGING — to see what's happening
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
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:ExpiryMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


}
