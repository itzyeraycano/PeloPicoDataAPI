using System;

namespace PeloPicoData.Core.DTOs
{
    public class PetDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get;set; } = string.Empty;
    }
}