using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Infrastructure.Persistence;
namespace Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;
        public EventRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Event>>GetAllAsync()
        {
            return await _context.Events.ToListAsync();//Como consigue la data
        }
        public async Task<Event?> GetByIdAsync(int id) => await _context.Events.FindAsync(id);
        public async Task<bool> AddAsync(Event evento)
        {
            await _context.Events.AddAsync(evento);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateAsync(Event evento)
        {
            _context.Events.Update(evento);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var evento = await _context.Events.FindAsync(id);
            if (evento == null)
                return false;
            _context.Events.Remove(evento);
            return await _context.SaveChangesAsync() > 0;//aqui se guarda el cambio en la base de datos
        }
    }
}
