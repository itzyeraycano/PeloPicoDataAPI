using System;

namespace PeloPicoData.Core.DTOs
{
    public class SanitationCampaignDto
    {
        public Guid Id { get; set; }
        public string CampaignType { get; set; } = string.Empty;
        public string OverallResult { get; set; } = string.Empty;
        public Guid FarmId { get; set; }
        public Guid VeterinarianId { get; set; }
        public Guid ShareToken { get; set; }
        public Guid VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public List<string> PositiveAnimals { get; set; } = new List<string>();
    }
}