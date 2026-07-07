using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.DTOs
{
    public class CreateVisitDto
    {
        public Guid FarmId { get; set; }
        public DateTime VisitDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
