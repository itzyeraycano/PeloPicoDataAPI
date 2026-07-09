using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PeloPicoData.Core.Entities
{
    public class PositiveAnimal
    {
        public Guid Id { get; set; }
        public Guid SanitationCampaignId { get; set; }
        public Guid AnimalId { get; set; }

        [ForeignKey("SanitationCampaignId")]
        public SanitationCampaign? SanitationCampaign { get; set; }

        [ForeignKey("AnimalId")]
        public FarmAnimal? Animal { get; set; }
    }
}