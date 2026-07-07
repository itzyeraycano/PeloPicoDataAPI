using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.Entities;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IClinicTreatmentRepository
    {
        Task<IEnumerable<ClinicTreatment>> GetByPetIdAsync(Guid petId);
        Task<ClinicTreatment> AddAsync(ClinicTreatment treatment);
    }
}