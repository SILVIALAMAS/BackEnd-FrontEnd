using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.ReservationDto
{//Sirve para recibir datos al reservar  

    public class ReserveSeatRequestDto//sirve para recibir la solicitud de reserva de asiento
    {
        public Guid SeatId { get; set; }
        public int UserId { get; set; } = 0;
        
    }
}
