using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.Interfaces.Repositories;
using Application.Dtos.SeatDto;
using Domain.Entities;  
namespace Application.UseCases.Seats.Queries
{
    //sirve para obtener todos los asientos disponibles de la base de datos
    public record GetAvailableSeatsQuery(int sectorId) : IRequest<List<SeatResponseDto>>;
    public class GetAvailableSeatsQueryHandler : IRequestHandler<GetAvailableSeatsQuery, List<SeatResponseDto>>
    {
        private readonly ISeatRepository _repo;
        public GetAvailableSeatsQueryHandler(ISeatRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<SeatResponseDto>> Handle(GetAvailableSeatsQuery req, CancellationToken ct)
        {
            var seats = await _repo.GetBySectorIdAsync(req.sectorId);
            return seats.Where(a=> a.Status==SeatStatus.Available)
                .Select(a => new SeatResponseDto
            {
                Id = a.Id,
                SectorId = a.SectorId,
                RowIdentifier = a.RowIdentifier,
                SeatNumber = a.SeatNumber,
                Status = a.Status
                }).ToList();
        }
    }
}
