using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.ReservationDto
{
    public class ConfirmReservationDto//sirve para confirmar a reserva para mudar o status da reserva de "Pendente" para "Confirmada"
    {
        public Guid ReservationId { get; set; }
        public int UserId { get; set; } = 0;
    }
}
