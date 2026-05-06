using Videoteca.Application.DTOs;

namespace Videoteca.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<AuthResponseDto> RegisterAsync(CreateClientDto dto);
    }
}