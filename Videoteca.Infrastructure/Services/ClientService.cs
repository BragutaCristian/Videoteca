using Microsoft.EntityFrameworkCore;
using System;
using Videoteca.Application.DTOs;
using Videoteca.Application.Interfaces;
using Videoteca.Domain.Entities;
using Videoteca.Infrastructure.Data;

namespace Videoteca.Infrastructure.Services
{
    public class ClientService : IClientService
    {
        private readonly AppDbContext _context;
        public ClientService(AppDbContext context) { _context = context; }

        public async Task<List<ClientDto>> GetAllAsync() =>
            await _context.Clients
                .Where(c => c.IsActive)
                .Select(c => new ClientDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Phone = c.Phone,
                    Address = c.Address,
                    Email = c.User.Email
                }).ToListAsync();

        public async Task<ClientDto?> GetByIdAsync(int id)
        {
            var c = await _context.Clients.FindAsync(id);
            if (c == null || !c.IsActive) return null;
            return new ClientDto
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Phone = c.Phone,
                Address = c.Address
            };
        }

        public async Task<ClientDto> CreateAsync(CreateClientDto dto)
        {
            var user = new User { Email = dto.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), Role = "Client" };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            var client = new Client
            {
                UserId = user.Id,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                Address = dto.Address
            };
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(client.Id) ?? throw new Exception("Client not found after creation");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return false;
            client.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}