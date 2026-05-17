using Microsoft.EntityFrameworkCore;
using System;
using Videoteca.Application.DTOs;
using Videoteca.Application.Interfaces;
using Videoteca.Domain.Entities;
using Videoteca.Infrastructure.Data;

namespace Videoteca.Infrastructure.Services
{
    public class RentalService : IRentalService
    {
        private readonly AppDbContext _context;
        private const decimal PenaltyPerDay = 2.00m; // 2 lei/zi intarziere

        public RentalService(AppDbContext context) { _context = context; }

        public async Task<List<RentalDto>> GetAllAsync() => await GetRentalsQuery().ToListAsync();
        public async Task<List<RentalDto>> GetActiveAsync() =>
            await GetRentalsQuery().Where(r => r.Status == "Active").ToListAsync();

        private IQueryable<RentalDto> GetRentalsQuery() =>
            _context.Rentals
                .Include(r => r.Client)
                .Include(r => r.Movie)
                .Include(r => r.Penalty)
                .Select(r => new RentalDto
                {
                    Id = r.Id,
                    ClientName = r.Client.FirstName + " " + r.Client.LastName,
                    MovieTitle = r.Movie.Title,
                    RentedAt = r.RentedAt,
                    ClientEmail = r.Client.User.Email,
                    DueDate = r.DueDate,
                    ReturnedAt = r.ReturnedAt,
                    Status = r.Status,
                    PenaltyAmount = r.Penalty != null ? r.Penalty.Amount : null
                });

        public async Task<RentalDto> CreateAsync(CreateRentalDto dto)
        {
            var movie = await _context.Movies.FindAsync(dto.MovieId);
            if (movie == null || movie.AvailableStock <= 0)
                throw new Exception("Filmul nu este disponibil.");

            var rental = new Rental
            {
                ClientId = dto.ClientId,
                MovieId = dto.MovieId,
                RentedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(dto.RentalDays),
                Status = "Active"
            };
            movie.AvailableStock--;
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();
            return await GetRentalsQuery().FirstAsync(r => r.Id == rental.Id);
        }

        public async Task<RentalDto> ReturnMovieAsync(int rentalId)
        {
            var rental = await _context.Rentals
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r => r.Id == rentalId);

            if (rental == null) throw new Exception("Inchirierea nu a fost gasita.");
            if (rental.Status == "Returned") throw new Exception("Filmul a fost deja returnat.");

            rental.ReturnedAt = DateTime.UtcNow;
            rental.Status = "Returned";
            rental.Movie.AvailableStock++;

            // Calcul penalitate daca e intarziat
            if (rental.ReturnedAt > rental.DueDate)
            {
                var daysLate = (int)(rental.ReturnedAt.Value - rental.DueDate).TotalDays;
                var penalty = new Penalty
                {
                    RentalId = rental.Id,
                    Amount = daysLate * PenaltyPerDay,
                    Reason = $"Intarziere {daysLate} zile x {PenaltyPerDay} lei/zi",
                    IsPaid = false
                };
                _context.Penalties.Add(penalty);
                rental.Status = "Overdue";
            }

            await _context.SaveChangesAsync();
            return await GetRentalsQuery().FirstAsync(r => r.Id == rental.Id);
        }
    }
}