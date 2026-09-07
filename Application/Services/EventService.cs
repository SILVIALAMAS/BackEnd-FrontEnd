using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos.EventDto;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application;
namespace Application.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repo;

        public EventService(IEventRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<EventResponseDto>> GetAllAsync()
        {
            var eventos = await _repo.GetAllAsync();
            return eventos.Select(e => new EventResponseDto
            {
                Id = e.Id,
                Name = e.Name,
                EventDate = e.EventDate,
                Venue = e.Venue,
                Status = e.Status
            }).ToList();
        }
        public async Task<EventResponseDto?> GetByIdAsync(int id)

        {
            var ev = await _repo.GetByIdAsync(id);
            return ev is null ? null : new EventResponseDto
            {
                Id = ev.Id,
                Name = ev.Name,
                EventDate = ev.EventDate,
                Venue = ev.Venue,
                Status = ev.Status
            };
        }
        public async Task<Result> CreateAsync(CreateEventDto dto)
        {
            var ev = new Event
            {
                Name = dto.Name,
                EventDate = dto.EventDate,
                Venue = dto.Venue,
                Status = dto.Status
            };
            var ok = await _repo.AddAsync(ev);
            return ok ? Result.FromSuccess("Evento creado exitosamente") : Result.FromFailure("Error al crear el evento");
        }
        public async Task<Result> UpdateAsync(int id, UpdateEventDto dto)
        {
            var ev = await _repo.GetByIdAsync(id);
            if (ev is null) return Result.FromFailure("Evento no encontrado",404);
            ev.Name = dto.Name;
            ev.Status = dto.Status;
            var ok = await _repo.UpdateAsync(ev);
            return ok ? Result.FromSuccess("Evento actualizado exitosamente") : Result.FromFailure("Error al actualizar el evento");
        }
    }
}
