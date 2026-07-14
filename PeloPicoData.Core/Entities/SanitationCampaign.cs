using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class SanitationCampaign
    {
        public Guid Id { get; set; }
        public string CampaignType { get; set; }
        public string OverallResult { get; set; }
        public Guid VisitId { get; set; }
        public Guid ShareToken { get; set; }
        public FarmVisit? Visit { get; set; }
        public ICollection<PositiveAnimal> PositiveAnimals { get; set; } = new List<PositiveAnimal>();
    }
}
