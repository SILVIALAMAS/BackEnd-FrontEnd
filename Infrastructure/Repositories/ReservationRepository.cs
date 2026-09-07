using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application;
using Infrastructure.Persistence;
namespace Infrastructure.Repositories
{
    public class ReservationRepository:IReservationRepository
    {
        //inyeccion de contexto de base de datos
        private readonly AppDbContext _context;
        public ReservationRepository(AppDbContext context)
        {
            _context = context;
        }
        //metodo para obtener todas las reservas
        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            return await _context.Reservations.ToListAsync();
        }
        //metodo para obtener reservas por id de usuario
        public async Task<IEnumerable<Reservation>> GetByUserIdAsync(int userId)
        {
            return await _context.Reservations.Where(r => r.UserId == userId).ToListAsync();
        }
        //metodo para obtener reserva por id
        public async Task<Reservation?> GetByIdAsync(Guid id)
        {
            return await _context.Reservations.FindAsync(id);
        }
        //metodo para agregar reserva
        public async Task<bool> AddAsync(Reservation reserva)
        {
           await _context.Reservations.AddAsync(reserva);
           return await _context.SaveChangesAsync() > 0;
        }
        //metodo para actualizar reserva
        public async Task<bool> UpdateAsync(Reservation reserva)
        {
            _context.Reservations.Update(reserva);
            return await _context.SaveChangesAsync() > 0;
        }
        //metodo para confirmar reserva y marcar asiento como vendido
        public async Task <Result>ConfirmarReservaAsync (Guid reservationId, int userId, CancellationToken ct)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                var reserva = await _context.Reservations.FindAsync(new object[] { reservationId }, ct);
                if (reserva == null)
                {
                    return Result.FromFailure("Reserva no encontrada",404);
                }
                if (reserva.UserId != userId)
                {
                    return Result.FromFailure("El usuario no tiene permiso para confirmar esta reserva",403);
                }
                if(reserva.Status!=ReservationStatus.Pending)
                    return Result.FromFailure("la reserva no esta en estado pendiente", 400);
                if (reserva.ExpiresAt < DateTime.UtcNow)
                    return Result.FromFailure("la reserva ha expirado", 400);
                //cambio de estado de la reserva a confirmada
                reserva.Status = ReservationStatus.Confirmed;
                //cambio de estado del asiento a ocupado
                var seat = await _context.Seats.FindAsync(new object[] { reserva.SeatId }, ct);
                if (seat == null)
                {
                   await transaction.RollbackAsync(ct);
                    return Result.FromFailure("Asiento no encontrado", 404);
                }
                seat.Status = SeatStatus.Sold;//el asiento queda vendido
                //guardar todo reserva y asiento
                await _context.SaveChangesAsync(ct);
                //confirmar transaccion
                await transaction.CommitAsync(ct);
                return Result.FromSuccess("Reserva confirmada exitosamente y asiento marcado como vendido");

            }

            catch (DbUpdateConcurrencyException)
            {
               //conflicto deshace todo
                await transaction.RollbackAsync(ct);
                return Result.FromFailure("Conflicto otra persona reservo al mismo tiempo",409);
            }
            catch(Exception)
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }
        //metodo para liberar reservas pendientes que han expirado
        public async Task<List<Reservation>>GetExpiredPendingAsync(CancellationToken ct=default)
        {
            var now = DateTime.UtcNow;
            return await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Pending && r.ExpiresAt < now)
                .ToListAsync(ct);
        }
    }
}
