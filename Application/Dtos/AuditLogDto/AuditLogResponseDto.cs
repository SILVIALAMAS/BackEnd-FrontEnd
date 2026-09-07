using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.UseCases.Events.Commands;
using Application.Interfaces.Repositories;


namespace Application.Dtos.AuditLogDto
{
    public class AuditLogResponseDto
    {
        public Guid Id { get; set; }
        public string Action { get; set; } = string.Empty;//create, update, delete
        public int? UserId { get; set; }
        public string EntityType { get; set; } = string.Empty;// significa el tipo de entidad que se está auditando, por ejemplo, "User", "Reservation", "Event", etc.
        public string EntityId { get; set; } = string.Empty;// significa el identificador único de la entidad que se está auditando, por ejemplo, el Id del usuario, el Id de la reserva, el Id del evento, etc.
       public string Details { get; set; } = string.Empty;// significa los detalles adicionales de la acción auditada, por ejemplo, los cambios realizados en la entidad, el estado anterior y el estado nuevo, etc.
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;// significa la fecha y hora en que se creó el registro de auditoría

    }
}
