using System;

namespace PeloPicoData.Core.DTOs
{
    public class ClinicTreatmentDto
    {
        public Guid Id { get; set; }
        public string?   Medication { get; set; } = string.Empty;
        public string? Dose { get; set; } = string.Empty;
        public string? Observations { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public Guid MedicalRecordId { get; set; }
    }
}