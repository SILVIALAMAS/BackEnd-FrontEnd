using System;
using System.Collections.Generic;
using System.Text;
using Application.Dtos.EventDto;
using Domain.Entities;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Dtos.SeatDto;
namespace Application.Services
{
    public class SeatService:ISeatService
    {
        private readonly ISeatRepository _repo;
        public SeatService (ISeatRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<SeatResponseDto>>GetAvailableBySectorIdAsync (int sectorId)
        {
            var seats = await _repo.GetBySectorIdAsync(sectorId);
            return seats.Where(s => s.Status==SeatStatus.Available).Select(s => new SeatResponseDto 
            {
                Id = s.Id,
                SectorId = s.SectorId,
                RowIdentifier = s.RowIdentifier,
                SeatNumber = s.SeatNumber,
                Status = s.Status
             }).ToList();
        }
    }
}
