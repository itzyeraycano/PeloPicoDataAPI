using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class PetVaccine
    {
        public Guid Id { get; set; }
        public string VaccineName { get; set; }
        public string BatchNumber { get; set; }
        public DateTime NextDoseDate { get; set; }
        public Guid MedicalRecordId { get; set; }

        public MedicalRecord MedicalRecord { get; set; }
    }
}
