using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class ClinicAppointment
    {
        public Guid Id { get; set; }
        public DateTime DateTime { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public string? Observations { get; set; } = string.Empty;
        public Guid PetId { get; set; }
        public Guid? VeterinarianId { get; set; }

        public User? Veterinarian { get; set; }
        public Pet Pet { get; set; }
    }
}