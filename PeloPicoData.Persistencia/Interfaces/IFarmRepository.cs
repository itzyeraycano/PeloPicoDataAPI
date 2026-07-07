using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistencia.Interfaces
{
    public interface IFarmRepository
    {
        Task<Farm> GetByIdAsync(Guid id);
        Task<List<Farm>> GetAllAsync();
        Task<List<Farm>> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<FarmVisit>> GetByVeterinarianIdAsync(Guid vetId);
        Task<IEnumerable<FarmVisit>> GetPendingAsync();
        Task AddAsync(Farm farm);
        Task UpdateAsync(Farm farm);
        Task DeleteAsync(Guid id);
    }
}