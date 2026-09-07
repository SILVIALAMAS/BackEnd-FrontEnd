using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence;
namespace Infrastructure.Repositories
{
    public class SectorRepository : ISectorRepository
    {
       private readonly AppDbContext _context;
        public SectorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Sector>> GetAllAsync()
        {
            return await _context.Sectors.ToListAsync();
        }
        public async Task<IEnumerable<Sector>> GetByEventIdAsync(int eventId)
        {
            return await _context.Sectors.Where(s => s.EventId == eventId).ToListAsync();
        }
        public async Task<Sector?> GetByIdAsync(int id)
        {
            return await _context.Sectors.FindAsync(id);
        }
        public async Task<bool> AddAsync(Sector sector)
        {
            await _context.Sectors.AddAsync(sector);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateAsync(Sector sector)
        {
            _context.Sectors.Update(sector);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var sector = await _context.Sectors.FindAsync(id);
            if (sector == null)
                return false;
            _context.Sectors.Remove(sector);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
