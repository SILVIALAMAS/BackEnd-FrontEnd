using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.Dtos.EventDto;
using Application.Interfaces.Services;
using Domain.Entities;
using Application.Interfaces.Repositories;

namespace Application.UseCases.Events.Commands
{
    public record CreateEventCommand(CreateEventDto Dto) : IRequest<Result>;
    public class  CreateEventCommadHandler:IRequestHandler<CreateEventCommand,Result>
    {
        private readonly IEventRepository _repo;
        public CreateEventCommadHandler(IEventRepository repo)
        {
            _repo = repo;
        }
        public async Task <Result>Handle(CreateEventCommand req, CancellationToken ct)
        {
            var evento = new Event
            {
                Name = req.Dto.Name,
                EventDate = req.Dto.EventDate,
                Venue = req.Dto.Venue,
                Status = req.Dto.Status
            };
            var ok= await _repo.AddAsync(evento);
            return  ok? Result.FromSuccess("Evento creado correctamente"):Result.FromFailure("Error al crear el evento");   
        }
    }

    
}
