using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
using Application.UseCases.Reservations.Commands;
using Application.Interfaces.Repositories;
using Application.Dtos.ReservationDto;
namespace Application.UseCases.Reservations.Queries
{
    //sirve para obtener todas las reservas de un usuario
    public record GetUserReservationsQuery(int userId) : IRequest<List<ReservationResponseDto>>;
    public class GetUserReservationsQueryHandler : IRequestHandler<GetUserReservationsQuery, List<ReservationResponseDto>>
    {
        private readonly IReservationRepository _repo;
        public GetUserReservationsQueryHandler(IReservationRepository repo)
        {  _repo = repo; 
        }
        public async Task<List<ReservationResponseDto>> Handle(GetUserReservationsQuery req, CancellationToken ct)
        {
            var reservations = await _repo.GetByUserIdAsync(req.userId);
            return reservations.Select(r => new ReservationResponseDto
            {
                Id = r.Id,
                UserId = r.UserId,
                SeatId = r.SeatId,
                Status = r.Status,
                ReservedAt = r.ReservedAt,
                ExpiresAt = r.ExpiresAt
            }).ToList();
        }
    }
}
