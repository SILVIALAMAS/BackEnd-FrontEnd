using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.Dtos.ReservationDto;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
namespace Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _resRepo;
        private readonly ISeatRepository _seatRepo;
        private readonly IAuditLogRepository _auditLogRepo;
        public ReservationService(IReservationRepository r, ISeatRepository s, IAuditLogRepository a)
        {
            _resRepo = r;
            _seatRepo = s;
            _auditLogRepo = a;
        }
        public async Task<List<ReservationResponseDto>> GetByUserIdAsync(int userId)
        {
            var reservations = await _resRepo.GetByUserIdAsync(userId);
            return reservations.Select(r => new ReservationResponseDto
            {
                Id = r.Id,
                UserId = r.UserId,
                SeatId = r.SeatId,
                Status = r.Status,
                ReservedAt = r.ReservedAt,
                ExpiresAt = r.ExpiresAt
            }).ToList();
        }
        //Reserva de asiento
        public async Task<Result> ReserveSeatAsync(ReserveSeatRequestDto dto)
        {
            var seat = await _seatRepo.GetByIdAsync(dto.SeatId);
            if (seat == null)
            {
                return Result.FromFailure("Seat not found", 404);
            }
            if (seat.Status != SeatStatus.Available) return Result.FromFailure("Seat is not available", 400);
            seat.Status = SeatStatus.Reserved;
            //verifica si se actualizo bien el asiento, si no se actualiza retorna un error
            if (!await _seatRepo.UpdateAsync(seat)) return Result.FromFailure("Failed to update seat status");
            //crear la reserva  
            var reservation = new Reservation
            {
                UserId = dto.UserId,
                SeatId = dto.SeatId,
                Status = ReservationStatus.Pending,
                ReservedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };
            await _resRepo.AddAsync(reservation);
            //Registrar en el log de auditoria
            await _auditLogRepo.AddAsync(new AuditLog
            {
                UserId = dto.UserId,
                EntityType = "Seat",
                Action = "RESERVA CREADA",
                EntityId = dto.SeatId.ToString(),//Guid -->string
                //CreatedAt = DateTime.UtcNow
            });
            return Result.FromSuccess("Reserva realizada,expira en 5 minutos");
        }
        //confirmar reserva
        public async Task<Result> ConfirmReservationAsync(ConfirmReservationDto dto)
        {
            var reservation = await _resRepo.GetByIdAsync(dto.ReservationId);
            if (reservation == null) return Result.FromFailure("Reservation not found", 404);
            if (reservation.UserId != dto.UserId) return Result.FromFailure("Unauthorized", 403);
           if(reservation.ExpiresAt < DateTime.UtcNow) return Result.FromFailure("Reservation has expired", 400);
            if (reservation.Status != ReservationStatus.Pending) return Result.FromFailure("Reservation is not pending", 400);

            //actualizar el estado de la reserva a confirmada
            reservation.Status = ReservationStatus.Confirmed;
            await _resRepo.UpdateAsync(reservation);
            var seat = await _seatRepo.GetByIdAsync(reservation.SeatId);
            seat!.Status = SeatStatus.Sold;//! quita la advertencia de que seat puede ser null, ya que se verifica antes de actualizar la reserva
            if (!await _seatRepo.UpdateAsync(seat)) return Result.FromFailure("Failed to update seat status");
            seat.Status = SeatStatus.Sold;
            if(!await _seatRepo.UpdateAsync(seat)) return Result.FromFailure("Failed to update seat status");
            if(!await _resRepo.UpdateAsync(reservation)) return Result.FromFailure("Failed to update reservation status");
            //Registrar en el log de auditoria
            await _auditLogRepo.AddAsync(new AuditLog
            {
                UserId = dto.UserId,
                EntityType = "Reservation",
                Action = "RESERVA CONFIRMADA",
                EntityId = dto.ReservationId.ToString(),
               // CreatedAt = DateTime.UtcNow
            });
            return Result.FromSuccess("Pago confirmado,entrada vendida");
        }
    }
}