using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.Entities;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IPetVaccineRepository
    {
        Task<IEnumerable<PetVaccine>> GetByPetIdAsync(Guid petId);
        Task<PetVaccine> AddAsync(PetVaccine vaccine);
    }
}