using Microsoft.EntityFrameworkCore;
using System;
using Videoteca.Application.DTOs;
using Videoteca.Application.Interfaces;
using Videoteca.Domain.Entities;
using Videoteca.Infrastructure.Data;

namespace Videoteca.Infrastructure.Services
{
    public class MovieService : IMovieService
    {
        private readonly AppDbContext _context;
        public MovieService(AppDbContext context) { _context = context; }

        public async Task<List<MovieDto>> GetAllAsync() =>
            await _context.Movies
                .Where(m => !m.IsDeleted)
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Genre = m.Genre,
                    Year = m.Year,
                    Director = m.Director,
                    TotalStock = m.TotalStock,
                    AvailableStock = m.AvailableStock
                }).ToListAsync();

        public async Task<MovieDto?> GetByIdAsync(int id)
        {
            var m = await _context.Movies.FindAsync(id);
            if (m == null || m.IsDeleted) return null;
            return new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Genre = m.Genre,
                Year = m.Year,
                Director = m.Director,
                TotalStock = m.TotalStock,
                AvailableStock = m.AvailableStock
            };
        }

        public async Task<MovieDto> CreateAsync(CreateMovieDto dto)
        {
            var movie = new Movie
            {
                Title = dto.Title,
                Genre = dto.Genre,
                Year = dto.Year,
                Director = dto.Director,
                TotalStock = dto.TotalStock,
                AvailableStock = dto.TotalStock
            };
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(movie.Id) ?? throw new Exception("Movie not found after creation");
        }

        public async Task<bool> UpdateAsync(int id, CreateMovieDto dto)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null || movie.IsDeleted) return false;
            movie.Title = dto.Title; movie.Genre = dto.Genre;
            movie.Year = dto.Year; movie.Director = dto.Director;
            movie.TotalStock = dto.TotalStock;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return false;
            movie.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}