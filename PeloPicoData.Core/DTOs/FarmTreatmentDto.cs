using System;

namespace PeloPicoData.Core.DTOs
{
    public class FarmTreatmentDto
    {
        public Guid Id { get; set; }
        public string Medication { get; set; } = string.Empty;
        public string Dose { get; set; } = string.Empty;
        public int WithdrawalPeriodDays { get; set; }
        public string EarTagNumber { get; set; } = string.Empty;
        public Guid FarmId { get; set; }
        public Guid VeterinarianId { get; set; }
        public Guid ShareToken { get; set; }
        public Guid VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string Observations { get; set; } = string.Empty;
    }
}