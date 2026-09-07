using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
        public enum SeatStatus
        {
            Available,//quiere decir que el asiento esta disponible para reservar
        Reserved,//quiere decir que el asiento esta reservado pero no confirmado
        Sold//quiere decir que el asiento esta vendido y no puede ser reservado
    }
        public class Seat
        {
            [Key]
            public Guid Id { get; set; }
            [Required]
            [ForeignKey(nameof(Sector))]
            public int SectorId { get; set; }
            [Required]
            public string RowIdentifier { get; set; } = string.Empty;
            [Required]
            public int SeatNumber { get; set; }
            [Required]
            public SeatStatus Status { get; set; } = SeatStatus.Available;
            //control de concurrencia (obligatorio segun diagrama uml)
            [Timestamp]
            public byte[] Version { get; set; } = Array.Empty<byte>();
            //Relaciones
            public Sector? Sector { get; set; }
            public Reservation? Reservation { get; set; }
        }
}
