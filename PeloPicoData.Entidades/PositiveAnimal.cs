using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class PositiveAnimal
    {
        public Guid Id { get; set; }
        public Guid SanitationCampaignId { get; set; }
        public string EarTagNumber { get; set; }

        public SanitationCampaign SanitationCampaign { get; set; }
    }
}
