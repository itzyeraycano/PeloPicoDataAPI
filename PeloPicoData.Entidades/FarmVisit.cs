using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class FarmVisit
    {
        public Guid Id { get; set; }
        public DateTime VisitDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public Guid VeterinarianId { get; set; }
        public Guid FarmId { get; set; }

        public User Veterinarian { get; set; }
        public Farm Farm { get; set; }
    }
}
