using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace Domain.Entities
{
    public class Event
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        [Required]
        public string Venue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        //relacion de 1 event a muchos sectores
        public ICollection<Sector> Sectors { get; set; } = new List<Sector>();



    }
}
