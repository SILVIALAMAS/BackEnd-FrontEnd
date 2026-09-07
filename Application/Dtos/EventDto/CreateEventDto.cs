using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.EventDto
{
    public class CreateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
