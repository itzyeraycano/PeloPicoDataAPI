using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Dominio
{
    public class Farm
    {
        public Guid Id { get; set; }
        public string RegistrationCode { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public Guid UserId { get; set; }
        public string FarmPhoto { get; set; }

        public User User { get; set; }
    }
}
