using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;


using FunnelAnalyser.Data;
using FunnelAnalyser.Models;
using FunnelAnalyser.DTOs;
using FunnelAnalyser.Helpers;

using Microsoft.Extensions.Configuration;
namespace FunnelAnalyser.Services
{
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // REGISTER
    public async Task<string> Register(RegisterDto request)
    {
        try{
        if (await _context.HrUsers.AnyAsync(x => x.Email == request.Email))
            return "Email already exists";

        PasswordHelper.CreatePasswordHash(request.Password, out byte[] hash, out byte[] salt);

        var user = new HrUser
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = Convert.ToBase64String(hash),
            PasswordSalt = Convert.ToBase64String(salt)
        };

        _context.HrUsers.Add(user);
        await _context.SaveChangesAsync();

        return "HR registered successfully";
        }
        catch(Exception ex)
            {  
            Console.WriteLine(ex.Message);
            return "An error occurred during registration";
            }
    }

    // LOGIN
    public async Task<string> Login(LoginDto request)
    {
        var user = await _context.HrUsers
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user == null)
            return "User not found";

        if (!PasswordHelper.VerifyPasswordHash(request.Password, user.PasswordHash, user.PasswordSalt))
            return "Invalid password";

        return CreateToken(user);
    }

    // FORGOT PASSWORD
    public async Task<string> ForgotPassword(string email)
    {
        var user = await _context.HrUsers.FirstOrDefaultAsync(x => x.Email == email);

        if (user == null)
            return "User not found";

        user.ResetToken = Guid.NewGuid().ToString();
        user.ResetTokenExpiry = DateTime.UtcNow.AddHours(1);

        await _context.SaveChangesAsync();

        return user.ResetToken; // later: send email
    }

    // RESET PASSWORD
    public async Task<string> ResetPassword(ResetPasswordDto request)
    {
        var user = await _context.HrUsers
            .FirstOrDefaultAsync(x => x.ResetToken == request.Token);

        if (user == null || user.ResetTokenExpiry < DateTime.UtcNow)
            return "Invalid or expired token";

        PasswordHelper.CreatePasswordHash(request.NewPassword, out byte[] hash, out byte[] salt);

        user.PasswordHash = Convert.ToBase64String(hash);
        user.PasswordSalt = Convert.ToBase64String(salt);
        user.ResetToken = null;
        user.ResetTokenExpiry = null;

        await _context.SaveChangesAsync();

        return "Password reset successful";
    }

    // PASSWORD HASHING
    /*private void CreatePasswordHash(string password, out byte[] hash, out byte[] salt)
    {
        using var hmac = new HMACSHA512();
        salt = hmac.Key;
        hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPasswordHash(string password, string storedHash, string storedSalt)
    {
        using var hmac = new HMACSHA512(Convert.FromBase64String(storedSalt));
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return computedHash.SequenceEqual(Convert.FromBase64String(storedHash));
    } */

    // JWT TOKEN
    private string CreateToken(HrUser user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim("UserId", user.Id.ToString())
        };

        var keyString = _config["Jwt:Key"] 
            ?? throw new Exception("JWT Key is missing");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
}