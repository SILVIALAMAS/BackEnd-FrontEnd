using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.Interfaces.Services;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Dtos.EventDto;
namespace Application.UseCases.Events.Commands
{
    public record DeleteEventCommand(int Id) : IRequest<Result>;
    public class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand, Result>
    {
        private readonly IEventRepository _repo;
        public DeleteEventCommandHandler(IEventRepository repo)
        {
            _repo = repo;
        }
        public async Task<Result> Handle(DeleteEventCommand req, CancellationToken ct)
        {
            var evento = await _repo.GetByIdAsync(req.Id);
            if (evento == null)
                return Result.FromFailure("Evento no encontrado", 404);
            await _repo.DeleteAsync(evento.Id);
            return Result.FromSuccess("Evento eliminado correctamente");
        }
    }
}
