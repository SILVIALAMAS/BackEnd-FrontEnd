using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos.EventDto
{
    public class UpdateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
