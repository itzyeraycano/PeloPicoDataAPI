using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.DTOs;

namespace PeloPicoData.Logic.Services
{
    public interface IFarmTreatmentService
    {
        Task<IEnumerable<FarmTreatmentDto>> GetAllTreatmentsAsync();
        Task<FarmTreatmentDto?> GetTreatmentByIdAsync(Guid id);
        Task<IEnumerable<FarmTreatmentDto>> GetTreatmentsByVisitIdAsync(Guid visitId);
        Task<FarmTreatmentDto?> GetTreatmentByShareTokenAsync(Guid shareToken);
        Task<bool> AddTreatmentAsync(FarmTreatmentDto dto);
    }
}