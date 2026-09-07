using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
namespace Application.Interfaces.Repositories
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task<Event?> GetByIdAsync(int id);
        Task<bool> AddAsync(Event evento);
        Task<bool> UpdateAsync(Event evento);  
        Task<bool> DeleteAsync(int id);
    }
}
