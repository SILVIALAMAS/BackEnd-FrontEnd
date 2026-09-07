using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.SectorDto
{
    public class CreateSectorDto//para agregar sectores a un evento, se necesita el id del evento, nombre del sector, precio y capacidad
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Capacity { get; set; }
    }
}
