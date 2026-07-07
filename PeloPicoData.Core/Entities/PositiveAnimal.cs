using System;

namespace PeloPicoData.Core.Entities
{
    public class PositiveAnimal
    {
        public Guid Id { get; set; }
        public Guid SanitationCampaignId { get; set; }
        public Guid AnimalId { get; set; }

        public SanitationCampaign? SanitationCampaign { get; set; }
        public FarmAnimal? Animal { get; set; }
    }
}