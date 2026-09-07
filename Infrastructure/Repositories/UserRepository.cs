using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence;
namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        public async Task<bool> AddAsync(User usuario)
        {
           await _context.Users.AddAsync(usuario);
           return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateAsync(User usuario)
        {
            _context.Users.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
