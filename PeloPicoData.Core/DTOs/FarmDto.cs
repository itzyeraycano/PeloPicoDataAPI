using System;

namespace PeloPicoData.Core.DTOs
{
    public class FarmDto
    {
        public Guid Id { get; set; }
        public string RegaCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}