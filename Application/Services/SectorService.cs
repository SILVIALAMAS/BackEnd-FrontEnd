using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos.EventDto;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Dtos.SectorDto;
namespace Application.Services
{
    public class SectorService : ISectorService
    {
        private readonly ISectorRepository _repo;
        public SectorService (ISectorRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<SectorResponseDto>>GetByEventIdAsync(int eventId)
        {
            var sectores = await _repo.GetByEventIdAsync(eventId);
            return sectores.Select(s => new SectorResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Capacity = s.Capacity,
                EventId = s.EventId,
                Price = s.Price
            }).ToList();
        }
        public async Task<Result>CreateAsync (CreateSectorDto dto)
        {
            var sector = new Sector
            {
                Name = dto.Name,
                Capacity = dto.Capacity,
                EventId = dto.EventId,
                Price = dto.Price
            };
            var ok= await _repo.AddAsync(sector);
            return ok ? Result.FromSuccess("Sector creado exitosamente") : Result.FromFailure("Error al crear el sector");
        }
    }
}
