using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class ClinicAppointment
    {
        public Guid Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public Guid PetId { get; set; }

        public Pet Pet { get; set; }
    }
}
