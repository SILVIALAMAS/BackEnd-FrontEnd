using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        //Relaciones 1 user puede tener muchas reservas y audiciones
        public ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();  
        public ICollection<AuditLog>? AuditLogs { get; set; } = new List<AuditLog>();
    }
}
