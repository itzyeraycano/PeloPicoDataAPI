using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.DTOs
{
    public class CreateAppointmentDto
    {
        public Guid PetId { get; set; }
        public DateTime DateTime { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Observations { get; set; } = string.Empty;
    }
}
