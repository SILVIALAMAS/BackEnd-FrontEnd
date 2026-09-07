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
    public record UpdateEventCommand (int Id, UpdateEventDto Dto) : IRequest<Result>;
    public class  UpdateEventCommandHandler:IRequestHandler<UpdateEventCommand,Result>
    {
        private readonly IEventRepository _repo;
        public UpdateEventCommandHandler(IEventRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result> Handle(UpdateEventCommand req, CancellationToken ct)
        {
            var evento = await _repo.GetByIdAsync(req.Id);
            if (evento == null)
                return Result.FromFailure("Evento no encontrado",404);
            evento.Name = req.Dto.Name;
            evento.Status = req.Dto.Status;
            
            var ok = await _repo.UpdateAsync(evento);
            return ok ? Result.FromSuccess("Evento actualizado correctamente") : Result.FromFailure("Error al actualizar el evento");
        }
    }
}
