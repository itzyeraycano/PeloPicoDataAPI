using System;

namespace PeloPicoData.Core.Entities
{
    public class FarmTreatment
    {
        public Guid Id { get; set; }
        public string Medication { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public int WithdrawalPeriodDays { get; set; }
        public Guid AnimalId { get; set; }
        public Guid VisitId { get; set; }
        public string Observations { get; set; } = string.Empty;

        public FarmVisit? Visit { get; set; }
        public FarmAnimal? Animal { get; set; }
    }
}