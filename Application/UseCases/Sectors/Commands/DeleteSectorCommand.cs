using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.Interfaces.Services;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Dtos.SectorDto;
namespace Application.UseCases.Sectors.Commands
{
    public record DeleteSectorCommand(int id) : IRequest<Result>;
    public class DeleteSectorCommandHandler : IRequestHandler<DeleteSectorCommand, Result>
    {
        private readonly ISectorRepository _repo;
        public DeleteSectorCommandHandler(ISectorRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result> Handle(DeleteSectorCommand req, CancellationToken ct)
        {
            var sector = await _repo.GetByIdAsync(req.id);
            if (sector == null)
                return Result.FromFailure("Sector no encontrado", 404);
            await _repo.DeleteAsync(sector.Id);
            return Result.FromSuccess("Sector eliminado correctamente");
        }
    }
}
