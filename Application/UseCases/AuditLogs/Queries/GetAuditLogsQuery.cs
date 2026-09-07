using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Application.Dtos.AuditLogDto;
using Domain.Entities;

namespace Application.UseCases.AuditLogs.Queries
{
    //obligatorio para obtener todos los logs de auditoria de la base de datos
    public record GetAuditLogsQuery : IRequest<List<AuditLogResponseDto>>;
    public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery,List<AuditLogResponseDto>>

    {
        private readonly IAuditLogRepository _repo;
        public GetAuditLogsQueryHandler(IAuditLogRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<AuditLogResponseDto>> Handle(GetAuditLogsQuery req, CancellationToken ct)
        {
            var logs = await _repo.GetAllAsync();
            var logDtos = logs.Select(l => new AuditLogResponseDto
            {
                UserId = l.UserId,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                Details = l.Details,
                CreateAt = l.CreateAt
            }).ToList();
            return logDtos; //retorna la lista de logs de auditoria en formato DTO
        }
    }
}
