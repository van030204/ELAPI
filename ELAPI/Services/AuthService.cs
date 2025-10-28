// ELAPI/Services/AuthService.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ELAPI.Dtos;
using ELAPI.Models;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

namespace ELAPI.Services;

public class AuthService : IAuthService
{
    private readonly IMongoCollection<User> _usersCollection;
    private readonly IConfiguration _configuration;

    public AuthService(IMongoDatabase database, IConfiguration configuration)
    {
        _usersCollection = database.GetCollection<User>("users");
        _configuration = configuration;
    }

    public async Task<User?> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _usersCollection.Find(u => u.Email == registerDto.Email).FirstOrDefaultAsync();
        if (existingUser != null)
        {
            return null; // Email đã tồn tại
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
        var newUser = new User
        {
            Email = registerDto.Email,
            FullName = registerDto.FullName,
            PasswordHash = passwordHash,
            Role = "User"
        };

        await _usersCollection.InsertOneAsync(newUser);
        return newUser;
    }

    public async Task<string?> LoginAsync(LoginDto loginDto)
    {
        var user = await _usersCollection.Find(u => u.Email == loginDto.Email).FirstOrDefaultAsync();
        if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return null; // Đăng nhập thất bại
        }

        return GenerateJwtToken(user);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["Secret"];
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(secretKey!);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id!),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}