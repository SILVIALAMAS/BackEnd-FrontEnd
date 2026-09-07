using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.ReservationDto
{
    public class ReservationResponseDto
    {
        public Guid Id { get; set; }
        public int UserId { get; set; } = 0;
        public Guid SeatId { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime ReservedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
//sirve para hacer reserva de un usuario 
