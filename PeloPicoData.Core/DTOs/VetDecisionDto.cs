using System;

namespace PeloPicoData.Core.DTOs
{
    public class VetDecisionDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public Guid VeterinarianId { get; set; }
        public bool IsAccepted { get; set; }
    }
}