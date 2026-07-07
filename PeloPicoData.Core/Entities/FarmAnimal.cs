using System;

namespace PeloPicoData.Core.Entities
{
    public class FarmAnimal
    {
        public Guid Id { get; set; }
        public string EarTagNumber { get; set; } = string.Empty;
        public Guid FarmId { get; set; }

        public Farm? Farm { get; set; }
    }
}