using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.UseCases.Sectors.Commands;
using Application.Interfaces.Repositories;
using Application.Dtos.SectorDto;
namespace Application.UseCases.Sectors.Queries
{
    //para obtener todos los sectores de un evento
    public record GetSectorsByEventQuery(int eventId) : IRequest<List<SectorResponseDto>>;
    public class GetSectorsByEventQueryHandler : IRequestHandler<GetSectorsByEventQuery, List<SectorResponseDto>>
    {
        private readonly ISectorRepository _repo;
        public GetSectorsByEventQueryHandler(ISectorRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<SectorResponseDto>> Handle(GetSectorsByEventQuery req, CancellationToken ct)
        {
            var sectors = await _repo.GetByEventIdAsync(req.eventId);
            return sectors.Select(s => new SectorResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Capacity = s.Capacity,
                Price = s.Price,
                EventId = s.EventId
            }).ToList();
        }
    }
}
