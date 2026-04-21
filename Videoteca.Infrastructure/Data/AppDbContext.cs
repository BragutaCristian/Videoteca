using Microsoft.EntityFrameworkCore;
using Videoteca.Domain.Entities;

namespace Videoteca.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Rental> Rentals => Set<Rental>();
        public DbSet<Penalty> Penalties => Set<Penalty>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasOne(u => u.Client)
                .WithOne(c => c.User)
                .HasForeignKey<Client>(c => c.UserId);

            modelBuilder.Entity<Client>()
                .HasMany(c => c.Rentals)
                .WithOne(r => r.Client)
                .HasForeignKey(r => r.ClientId);

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Rentals)
                .WithOne(r => r.Movie)
                .HasForeignKey(r => r.MovieId);

            modelBuilder.Entity<Rental>()
                .HasOne(r => r.Penalty)
                .WithOne(p => p.Rental)
                .HasForeignKey<Penalty>(p => p.RentalId);

            modelBuilder.Entity<Penalty>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}