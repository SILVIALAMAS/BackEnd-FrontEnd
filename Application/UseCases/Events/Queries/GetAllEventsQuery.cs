using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.UseCases.Events.Commands;
using Application.Interfaces.Repositories;
using Application.Dtos.EventDto;
namespace Application.UseCases.Events.Queries
{
    //sirve para obtener todos los eventos de la base de datos
    public record GetAllEventsQuery : IRequest<List<EventResponseDto>>;
    public class GetAllEventsQueryHandler : IRequestHandler<GetAllEventsQuery, List<EventResponseDto>>
    {
        private readonly IEventRepository _repo;
        public GetAllEventsQueryHandler(IEventRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<EventResponseDto>> Handle(GetAllEventsQuery req, CancellationToken ct)
        {
            var events = await _repo.GetAllAsync();
            return events.Select(e=>new EventResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    EventDate = e.EventDate,
                    Venue = e.Venue,
                    Status = e.Status
            }).ToList();
        }
    }
}
