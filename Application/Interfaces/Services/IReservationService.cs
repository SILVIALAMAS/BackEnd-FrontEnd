using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Application.Dtos.ReservationDto;
namespace Application.Interfaces.Services
{
    public interface IReservationService
    {
        Task<List<ReservationResponseDto>> GetByUserIdAsync(int userId);
        Task<Result> ReserveSeatAsync(ReserveSeatRequestDto dto);
        Task<Result> ConfirmReservationAsync(ConfirmReservationDto dto);   
    }
}
