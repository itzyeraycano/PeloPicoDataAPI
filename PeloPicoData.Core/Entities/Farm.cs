using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class Farm
    {
        public Guid Id { get; set; }
        public string RegaCode { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public Guid UserId { get; set; }

        public User User { get; set; } = null!;
        public ICollection<FarmVisit> FarmVisits { get; set; } = new List<FarmVisit>();
        public ICollection<FarmAnimal> Animals { get; set; } = new List<FarmAnimal>();
    }
}
