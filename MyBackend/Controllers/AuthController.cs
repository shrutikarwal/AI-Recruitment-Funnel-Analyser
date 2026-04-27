using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FunnelAnalyser.DTOs;
using FunnelAnalyser.Services;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
        => Ok(await _authService.Register(request));

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
        => Ok(await _authService.Login(request));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto request)
        => Ok(await _authService.ForgotPassword(request.Email));

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto request)
        => Ok(await _authService.ResetPassword(request));
}