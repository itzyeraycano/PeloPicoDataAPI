using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Interfaces
{
    public interface IFarmVisitRepository
    {
        Task<IEnumerable<FarmVisit>> GetByFarmIdAsync(Guid farmId);
        Task<IEnumerable<FarmVisit>> GetByVeterinarianIdAsync(Guid vetId);
        Task<IEnumerable<FarmVisit>> GetPendingAsync();
        Task<FarmVisit?> GetByIdAsync(Guid id);
        Task UpdateAsync(FarmVisit visit);
        Task<FarmVisit> AddAsync(FarmVisit visit);
        Task DeleteAsync(FarmVisit visit);
    }
}
