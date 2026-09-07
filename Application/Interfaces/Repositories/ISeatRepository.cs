using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
namespace Application.Interfaces.Repositories
{
    public interface ISeatRepository
    {
        Task<IEnumerable<Seat>> GetAllAsync();
        Task<IEnumerable<Seat>> GetBySectorIdAsync(int sectorId);
        Task<IEnumerable<Seat>> GetByEventIdAsync(int eventId);
        Task<Seat?> GetByIdAsync(Guid id);
        Task<bool>UpdateAsync(Seat seat);
    }
}
