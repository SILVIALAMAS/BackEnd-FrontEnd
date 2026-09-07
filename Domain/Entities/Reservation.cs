using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace Domain.Entities
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }
    public class Reservation
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        [Required] [ForeignKey(nameof(Seat))]
        public Guid SeatId { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }=DateTime.UtcNow.AddMinutes(5); // Expira en 5 minutos
        //Relaciones
        public User? User { get; set; }
        public Seat? Seat { get; set; }
    }
}
