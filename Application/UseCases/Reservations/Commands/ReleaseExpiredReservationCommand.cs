using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Application.Interfaces.Services;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Application.UseCases.Reservations.Commands
{
    public record ReleaseExpiredReservationCommand : IRequest<Result>;
    public class ReleaseExpiredReservationCommandHandler : IRequestHandler<ReleaseExpiredReservationCommand, Result>
    {
        private readonly IReservationRepository _resRepo;
        private readonly IAuditLogRepository _auditLogRepo;
        private readonly ISeatRepository _seatRepo;
        public ReleaseExpiredReservationCommandHandler(IReservationRepository r, IAuditLogRepository a, ISeatRepository s)
        {
            _resRepo = r;
            _auditLogRepo = a;
            _seatRepo = s;
        }
        public async Task<Result> Handle(ReleaseExpiredReservationCommand req, CancellationToken ct)
        {
            var vencidas = await _resRepo.GetExpiredPendingAsync();
            int liberadas = 0;
            foreach (var res in vencidas)
            {
                res.Status = ReservationStatus.Cancelled;
                await _resRepo.UpdateAsync(res);
                //cambio de estado del asiento a disponible
                var seat = await _seatRepo.GetByIdAsync(res.SeatId);
                seat!.Status = SeatStatus.Available;
                await _seatRepo.UpdateAsync(seat);
                await _auditLogRepo.AddAsync(new AuditLog
                {
                    UserId = 0,
                    Action = "Reserva expirada",
                    EntityType = "Seat",
                    EntityId = res.SeatId.ToString(),
                    CreateAt = DateTime.UtcNow
                });
                liberadas++;
            } 
            
            return Result.FromSuccess("Reservas expiradas liberadas correctamente");
        }

    }
}
