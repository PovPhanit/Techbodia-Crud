using Techbodia.API.DTOs;
using Techbodia.API.Models;

namespace Techbodia.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<User?> GetUserByIdAsync(Guid id);
    }
}
