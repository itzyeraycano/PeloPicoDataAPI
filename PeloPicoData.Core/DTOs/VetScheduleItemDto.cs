using System;

namespace PeloPicoData.Core.DTOs
{
    public class VetScheduleItemDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string TargetName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}