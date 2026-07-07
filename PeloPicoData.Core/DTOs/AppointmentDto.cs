using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.DTOs
{
    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public DateTime DateTime { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string PetName { get; set; } = string.Empty;
        public Guid PetId { get; set; }
        public string Observations { get; set; } = string.Empty;
        public Guid? VeterinarianId { get; set; }
        public string VeterinarianName { get; set; } = string.Empty;
    }
}
