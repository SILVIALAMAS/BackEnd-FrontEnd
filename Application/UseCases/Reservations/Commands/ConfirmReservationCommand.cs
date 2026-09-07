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
    //lo que el controlador envia solo los datos necesarios para confirmar la reserva
    public record ConfirmReservationCommand (Guid ReservationId, int UserId) : IRequest<Result>;
    public class ConfirmReservationCommandHandler : IRequestHandler<ConfirmReservationCommand, Result>
    {
        private readonly IReservationRepository _resRepo;
        private readonly IAuditLogRepository _auditLogRepo;
        
        public ConfirmReservationCommandHandler(IReservationRepository r, IAuditLogRepository a)
        {
           _resRepo =r;
           _auditLogRepo=a;
           
        }
        public async Task<Result> Handle(ConfirmReservationCommand req, CancellationToken ct)

        { //el repositorio se encarga de reserva, asiento y transaccion , por lo que no es necesario inyectar el repositorio de asiento ni la base de datos
            var result = await _resRepo.ConfirmarReservaAsync(req.ReservationId, req.UserId, ct);
            //Auditoria
            if (result.Success)
            {
                await _auditLogRepo.AddAsync(new AuditLog
                {
                    Action = "Reserva confirmada",
                    EntityType = "Reservation",
                    EntityId = req.ReservationId.ToString(),
                    UserId = req.UserId,
                    CreateAt = DateTime.UtcNow
                });
            }return result;
        }
    }
}
