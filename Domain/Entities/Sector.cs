using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Domain.Entities
{
    public class Sector
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [ForeignKey (nameof(Event))]
        public int EventId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Column (TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        //Relaciones
        public Event? Event { get; set; }
        public ICollection<Seat>? Seats { get; set; }=new List<Seat>();
    }
}
