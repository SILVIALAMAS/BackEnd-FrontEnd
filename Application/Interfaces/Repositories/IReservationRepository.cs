using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
namespace Application.Interfaces.Repositories
{
    public interface IReservationRepository
    {
        Task<IEnumerable<Reservation>> GetAllAsync();
        Task<IEnumerable<Reservation>> GetByUserIdAsync(int userId);
        Task<Reservation?> GetByIdAsync(Guid id);
        Task<bool> AddAsync(Reservation reserva);
        Task<bool> UpdateAsync(Reservation reserva);
        Task<Result> ConfirmarReservaAsync(Guid reservationId, int userId, CancellationToken ct);
        Task<List<Reservation>> GetExpiredPendingAsync(CancellationToken ct = default);
    }
}
