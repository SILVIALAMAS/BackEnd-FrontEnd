using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
namespace Application.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog registro);
        Task <List<AuditLog>> GetAllAsync();
    }
}
