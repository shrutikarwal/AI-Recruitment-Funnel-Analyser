using System.Threading.Tasks;
using FunnelAnalyser.DTOs;

namespace FunnelAnalyser.Services
{
    public interface IAuthService
    {
        Task<string> Register(RegisterDto request);
        Task<string> Login(LoginDto request);
        Task<string> ForgotPassword(string email);
        Task<string> ResetPassword(ResetPasswordDto request);
    }
}