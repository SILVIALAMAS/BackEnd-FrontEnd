using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
namespace Application.Interfaces.Repositories
{
    public interface ISectorRepository
    {
        Task<IEnumerable<Sector>> GetAllAsync();
        Task<IEnumerable<Sector>> GetByEventIdAsync(int eventId);
        Task<Sector?> GetByIdAsync(int id);
        Task<bool> AddAsync (Sector sector);
        Task<bool> UpdateAsync(Sector sector);
        Task<bool> DeleteAsync(int id);
    }
}
