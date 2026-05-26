using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Videoteca.Application.DTOs;

namespace Videoteca.Application.Interfaces
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetAllAsync();
        Task<MovieDto?> GetByIdAsync(int id);
        Task<MovieDto> CreateAsync(CreateMovieDto dto);
        Task<bool> UpdateAsync(int id, CreateMovieDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
