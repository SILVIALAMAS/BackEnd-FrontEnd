using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.Dtos.SectorDto;
namespace Application.Interfaces.Services
{
    public interface ISectorService
    {
        Task<List<SectorResponseDto>> GetByEventIdAsync(int eventId);
        Task<Result> CreateAsync(CreateSectorDto dto);
    }
}
