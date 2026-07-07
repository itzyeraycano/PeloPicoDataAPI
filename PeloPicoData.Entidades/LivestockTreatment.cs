using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class LivestockTreatment
    {
        public Guid Id { get; set; }
        public string Medication { get; set; }
        public string Dosage { get; set; }
        public int WithdrawalPeriodDays { get; set; }
        public string EarTagNumber { get; set; }
        public Guid VisitId { get; set; }
        public string Observations { get; set; }

        public FarmVisit Visit { get; set; }
    }
}
