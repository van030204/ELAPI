// ELAPI/Controllers/AuthController.cs
using ELAPI.Dtos;
using ELAPI.Services; // Thêm using này
using Microsoft.AspNetCore.Mvc;

namespace ELAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService; // Thay thế các phụ thuộc cũ

    public AuthController(IAuthService authService) // Sửa constructor
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var newUser = await _authService.RegisterAsync(registerDto);
        if (newUser == null)
        {
            return BadRequest("Email đã được sử dụng.");
        }
        return Ok(new { message = "Đăng ký tài khoản thành công." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var token = await _authService.LoginAsync(loginDto);
        if (token == null)
        {
            return Unauthorized("Email hoặc mật khẩu không chính xác.");
        }
        return Ok(new LoginResponseDto { Token = token });
    }
}