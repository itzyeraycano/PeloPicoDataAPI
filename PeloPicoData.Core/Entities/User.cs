using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Core.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Role { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string NIF { get; set; }
        public string LicenseNumber { get; set; }

        public ICollection<Farm> Farms { get; set; } = new List<Farm>();
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
        public ICollection<FarmVisit> FarmVisits { get; set; } = new List<FarmVisit>();
        public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
    }
}
