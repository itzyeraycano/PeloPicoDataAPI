using System;

namespace PeloPicoData.Core.DTOs
{
    public class MedicalRecordDto
    {
        public Guid Id { get; set; }
        public DateTime RecordDate { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public Guid PetId { get; set; }
        public Guid VeterinarianId { get; set; }
    }
}