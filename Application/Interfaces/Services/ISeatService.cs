using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.Dtos.SeatDto;
namespace Application.Interfaces.Services
{
    public interface ISeatService
    {
        Task<List<SeatResponseDto>> GetAvailableBySectorIdAsync(int sectorId);
        
    }
}
