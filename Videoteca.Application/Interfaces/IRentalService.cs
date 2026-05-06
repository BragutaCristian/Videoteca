using Videoteca.Application.DTOs;

namespace Videoteca.Application.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalDto>> GetAllAsync();
        Task<List<RentalDto>> GetActiveAsync();
        Task<RentalDto> CreateAsync(CreateRentalDto dto);
        Task<RentalDto> ReturnMovieAsync(int rentalId);
    }
}