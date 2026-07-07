using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.DTOs
{
    public class VaccineDto
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime? NextDoseDate { get; set; }
    }
}
