using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence;
namespace Infrastructure.Repositories
{
    public class SeatRepository : ISeatRepository
    {
        private readonly AppDbContext _context;
        public SeatRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Seat>> GetAllAsync()
        {
            return await _context.Seats.ToListAsync();
        }
        public async Task<IEnumerable<Seat>> GetBySectorIdAsync(int sectorId)
        {
            return await _context.Seats.Where(s => s.SectorId == sectorId).ToListAsync();
        }
        public async Task<IEnumerable<Seat>> GetByEventIdAsync(int eventId)
        {
            return await _context.Seats.Include(s => s.Sector).Where(s => s.Sector!.EventId == eventId).ToListAsync();
        }
        public async Task<Seat?> GetByIdAsync(Guid id)
        {
            return await _context.Seats.FindAsync(id);
        }
        public async Task<bool> UpdateAsync(Seat seat)
        {
            _context.Entry(seat).State = EntityState.Modified;
            try
            {
                return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}

