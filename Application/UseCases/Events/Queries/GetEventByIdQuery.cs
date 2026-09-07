using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.UseCases.Events.Commands;
using Application.Interfaces.Repositories;
using Application.Dtos.EventDto;
namespace Application.UseCases.Events.Queries
{
    public record GetEventByIdQuery(int id) : IRequest<EventResponseDto?>;
    public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventResponseDto?>
    {
        private readonly IEventRepository _repo=null!;//no t preocupes yo m encargo de q no sea null
        public async Task<EventResponseDto?> Handle(GetEventByIdQuery req, CancellationToken ct)
        {
            var e = await _repo.GetByIdAsync(req.id);
            if (e == null) return null;
            return new EventResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                EventDate = e.EventDate,
                Venue = e.Venue,
                Status = e.Status
            };
        }
    }
}
