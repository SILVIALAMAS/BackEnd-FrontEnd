using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.Dtos.EventDto;
using System.Runtime.InteropServices;
namespace Application.Interfaces.Services
{
    public interface IEventService
    {
        Task<List<EventResponseDto>> GetAllAsync();
        Task<EventResponseDto?> GetByIdAsync(int id);
        Task<Result> CreateAsync(CreateEventDto dto);
        Task<Result>UpdateAsync(int id, UpdateEventDto dto);
    }
}
