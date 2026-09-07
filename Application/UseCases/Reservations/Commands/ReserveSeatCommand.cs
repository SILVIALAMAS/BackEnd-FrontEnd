using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Application.Interfaces.Services;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Dtos.ReservationDto;


namespace Application.UseCases.Reservations.Commands
{
    public record ReserveSeatCommand(ReserveSeatRequestDto Dto) : IRequest<Result>;
    public class ReserveSeatCommandHandler : IRequestHandler<ReserveSeatCommand, Result>
    {
        private readonly ISeatRepository _seatRepo;
        private readonly IReservationRepository _resRepo;
        private readonly IAuditLogRepository _auditLogRepo;
        public ReserveSeatCommandHandler(ISeatRepository s, IReservationRepository r, IAuditLogRepository a)
        {
            _seatRepo = s;
            _resRepo = r;
            _auditLogRepo = a;
        }
        public async Task<Result> Handle(ReserveSeatCommand req, CancellationToken ct)
        {
            var seat = await _seatRepo.GetByIdAsync(req.Dto.SeatId);
            if (seat is null)
            {
                return Result.FromFailure("Asiento no existente", 404);
            }
            if (seat.Status != SeatStatus.Available)
            {
                return Result.FromFailure("Asiento no disponible", 400);
            }
            seat.Status = SeatStatus.Reserved;
            try
            {
                await _seatRepo.UpdateAsync(seat);
            }
            catch (DbUpdateConcurrencyException)
            {
                await _auditLogRepo.AddAsync(new AuditLog
                {
                    UserId = req.Dto.UserId,
                    Action = "RESERVA _ATTEMPT CONFLICT",
                    EntityType = "seat",
                    EntityId = seat.Id.ToString(),
                    CreateAt = DateTime.UtcNow,

                });
                return Result.FromFailure("Conflicto de concurrencia al reservar el asiento", 409);
            }
            var reserva = new Reservation
            {
                SeatId = req.Dto.SeatId,
                UserId = req.Dto.UserId,
                Status = ReservationStatus.Pending,
                ReservedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };
            await _resRepo.AddAsync(reserva);
            await _auditLogRepo.AddAsync(new AuditLog
            {
                UserId = req.Dto.UserId,
                Action = "RESERVA _SUCESS",
                EntityType = "Seat",
                EntityId = seat.Id.ToString(),
                CreateAt = DateTime.UtcNow,
            });
            return Result.FromSuccess("Asiento reservado ,expira en 5 minutos");
        }
    }
}
