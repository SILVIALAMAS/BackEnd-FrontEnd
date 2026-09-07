using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class AuditLog
    {
        [Key]
        public Guid Id { get; set; }
        //Puede ser nulo para procesos automaticos  
        [ForeignKey(nameof(User))]
        public int? UserId { get; set; }
        [Required]
        public string EntityType { get; set; } = string.Empty;//Reservation, Seat
        [Required]
        public string Action { get; set; } = string.Empty;
        //Reserve_Attempt, Reserve_Success, Reserve_Fail
        [Required]
        public string EntityId { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;//Json con metadatos  
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        //Relaciones
        public User? User { get; set; } 
    }
}
