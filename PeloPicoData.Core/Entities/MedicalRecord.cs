using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class MedicalRecord
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string Diagnosis { get; set; }
        public Guid PetId { get; set; }
        public Guid VeterinarianId { get; set; }

        public Pet Pet { get; set; } = null!;
        public User Veterinarian { get; set; } = null!;
        public ICollection<ClinicTreatment> ClinicTreatments { get; set; } = new List<ClinicTreatment>();
        public ICollection<PetVaccine> PetVaccines { get; set; } = new List<PetVaccine>();
    }
}
