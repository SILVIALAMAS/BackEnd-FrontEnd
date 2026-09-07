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
    public record CreateSectorCommand(CreateSectorDto Dto) : IRequest<Result>;
    public class CreateSectorCommandHandler : IRequestHandler<CreateSectorCommand, Result>
    {
        private readonly ISectorRepository _repo;
        public CreateSectorCommandHandler(ISectorRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result> Handle(CreateSectorCommand req, CancellationToken ct)
        {
            var sector = new Sector
            {
                EventId = req.Dto.EventId,
                Name = req.Dto.Name,
                Price = req.Dto.Price,
                Capacity = req.Dto.Capacity
            };
            var ok= await _repo.AddAsync(sector);
            return ok? Result.FromSuccess("Sector creado correctamente") : Result.FromFailure("Error al crear el sector");
        }
    }
}
