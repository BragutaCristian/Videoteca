using Videoteca.Application.DTOs;

namespace Videoteca.Application.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientDto>> GetAllAsync();
        Task<ClientDto?> GetByIdAsync(int id);
        Task<ClientDto> CreateAsync(CreateClientDto dto);
        Task<bool> DeleteAsync(int id);
    }
}