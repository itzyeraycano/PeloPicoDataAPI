using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class ClinicTreatment
    {
        public Guid Id { get; set; }
        public string Medication { get; set; }
        public string Dosage { get; set; }
        public string Observations { get; set; }
        public Guid MedicalRecordId { get; set; }

        public MedicalRecord MedicalRecord { get; set; }
    }
}
