using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.DTOs
{
    public class FarmVisitDto
    {
        public Guid Id { get; set; }
        public DateTime VisitDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid FarmId { get; set; }
        public string FarmName { get; set; } = string.Empty;
        public Guid? VeterinarianId { get; set; }
        public string VeterinarianName { get; set; } = string.Empty;
    }
}
