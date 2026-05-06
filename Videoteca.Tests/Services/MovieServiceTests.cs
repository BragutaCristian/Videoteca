using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Videoteca.Application.DTOs;
using Videoteca.Domain.Entities;
using Videoteca.Infrastructure.Data;
using Videoteca.Infrastructure.Services;

namespace Videoteca.Tests.Services;

public class MovieServiceTests
{
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOnlyNonDeletedMovies()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.AddRange(
            new Movie
            {
                Id = 1,
                Title = "Inception",
                Genre = "Sci-Fi",
                Year = 2010,
                Director = "Nolan",
                TotalStock = 3,
                AvailableStock = 3,
                IsDeleted = false
            },
            new Movie
            {
                Id = 2,
                Title = "Interstellar",
                Genre = "Sci-Fi",
                Year = 2014,
                Director = "Nolan",
                TotalStock = 2,
                AvailableStock = 2,
                IsDeleted = false
            },
            new Movie
            {
                Id = 3,
                Title = "Film Sters",
                Genre = "Drama",
                Year = 2000,
                Director = "Cineva",
                TotalStock = 1,
                AvailableStock = 1,
                IsDeleted = true
            }
        );
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        // ── ACT ──
        var result = await service.GetAllAsync();

        // ── ASSERT ──
        result.Should().HaveCount(2);
        result.Should().NotContain(m => m.Title == "Film Sters");
        result.Should().AllSatisfy(m => m.Title.Should().NotBeNullOrEmpty());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectMovie_WhenMovieExists()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.Add(new Movie
        {
            Id = 1,
            Title = "Inception",
            Genre = "Sci-Fi",
            Year = 2010,
            Director = "Nolan",
            TotalStock = 3,
            AvailableStock = 2,
            IsDeleted = false
        });
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        // ── ACT ──
        var result = await service.GetByIdAsync(1);

        // ── ASSERT ──
        result.Should().NotBeNull();
        result!.Title.Should().Be("Inception");
        result.Director.Should().Be("Nolan");
        result.Year.Should().Be(2010);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenMovieIsDeleted()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.Add(new Movie
        {
            Id = 1,
            Title = "Film Sters",
            Genre = "Drama",
            Year = 2000,
            Director = "Cineva",
            TotalStock = 1,
            AvailableStock = 1,
            IsDeleted = true
        });
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        // ── ACT ──
        var result = await service.GetByIdAsync(1);

        // ── ASSERT ──
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveMovieAndReturnDto()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();
        var service = new MovieService(context);

        var dto = new CreateMovieDto
        {
            Title = "The Dark Knight",
            Genre = "Action",
            Year = 2008,
            Director = "Nolan",
            TotalStock = 5
        };

        // ── ACT ──
        var result = await service.CreateAsync(dto);

        // ── ASSERT ──
        result.Should().NotBeNull();
        result.Title.Should().Be("The Dark Knight");
        result.AvailableStock.Should().Be(5);
        context.Movies.Count().Should().Be(1);
    }

    [Fact]
    public async Task DeleteAsync_ShouldSoftDeleteMovie()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.Add(new Movie
        {
            Id = 1,
            Title = "Inception",
            Genre = "Sci-Fi",
            Year = 2010,
            Director = "Nolan",
            TotalStock = 3,
            AvailableStock = 3,
            IsDeleted = false
        });
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        // ── ACT ──
        var result = await service.DeleteAsync(1);

        // ── ASSERT ──
        result.Should().BeTrue();
        var movieInDb = await context.Movies.FindAsync(1);
        movieInDb!.IsDeleted.Should().BeTrue();
        context.Movies.Count().Should().Be(1);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateMovie_WhenMovieExists()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.Add(new Movie
        {
            Id = 1,
            Title = "Titlu Vechi",
            Genre = "Drama",
            Year = 2000,
            Director = "Director Vechi",
            TotalStock = 2,
            AvailableStock = 2,
            IsDeleted = false
        });
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        var updateDto = new CreateMovieDto
        {
            Title = "Titlu Nou",
            Genre = "Action",
            Year = 2024,
            Director = "Director Nou",
            TotalStock = 10
        };

        // ── ACT ──
        var result = await service.UpdateAsync(1, updateDto);

        // ── ASSERT ──
        result.Should().BeTrue();
        var movieInDb = await context.Movies.FindAsync(1);
        movieInDb!.Title.Should().Be("Titlu Nou");
        movieInDb.Genre.Should().Be("Action");
        movieInDb.Year.Should().Be(2024);
        movieInDb.Director.Should().Be("Director Nou");
        movieInDb.TotalStock.Should().Be(10);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenMovieDoesNotExist()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();
        var service = new MovieService(context);

        var updateDto = new CreateMovieDto
        {
            Title = "Orice",
            Genre = "Orice",
            Year = 2024,
            Director = "Orice",
            TotalStock = 1
        };

        // ── ACT ──
        var result = await service.UpdateAsync(999, updateDto);

        // ── ASSERT ──
        result.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenMovieIsDeleted()
    {
        // ── ARRANGE ──
        using var context = CreateInMemoryContext();

        context.Movies.Add(new Movie
        {
            Id = 1,
            Title = "Film Sters",
            Genre = "Drama",
            Year = 2000,
            Director = "Cineva",
            TotalStock = 1,
            AvailableStock = 1,
            IsDeleted = true
        });
        await context.SaveChangesAsync();

        var service = new MovieService(context);

        var updateDto = new CreateMovieDto
        {
            Title = "Titlu Nou",
            Genre = "Action",
            Year = 2024,
            Director = "Altul",
            TotalStock = 5
        };

        // ── ACT ──
        var result = await service.UpdateAsync(1, updateDto);

        // ── ASSERT ──
        result.Should().BeFalse();
        var movieInDb = await context.Movies.FindAsync(1);
        movieInDb!.Title.Should().Be("Film Sters");
    }
}