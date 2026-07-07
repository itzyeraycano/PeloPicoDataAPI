using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class MedicalRecord
    {
        public Guid Id { get; set; }
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; }
        public Guid PetId { get; set; }
        public Guid VeterinarianId { get; set; }

        public Pet Pet { get; set; }
        public User Veterinarian { get; set; }
    }
}
