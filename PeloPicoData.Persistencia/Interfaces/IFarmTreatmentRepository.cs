using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public interface IFarmTreatmentRepository
    {
        Task<IEnumerable<FarmTreatment>> GetAllAsync();
        Task<FarmTreatment?> GetByIdAsync(Guid id);
        Task<IEnumerable<FarmTreatment>> GetByVisitIdAsync(Guid visitId);
        Task<FarmTreatmentDto?> GetTreatmentByShareTokenAsync(Guid shareToken);
        Task<bool> AddTreatmentAsync(FarmTreatment treatment, string earTagNumber, Guid farmId, Guid veterinarianId, DateTime visitDate);

    }
}