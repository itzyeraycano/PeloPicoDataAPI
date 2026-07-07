using PeloPicoData.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IFarmVisitService
    {
        Task<IEnumerable<FarmVisitDto>> GetVisitsByFarmIdAsync(Guid farmId);
        Task<IEnumerable<FarmVisitDto>> GetVisitsByVeterinarianIdAsync(Guid vetId);
        Task<IEnumerable<FarmVisitDto>> GetPendingVisitsAsync();
        Task<bool> RespondToVisitAsync(VetDecisionDto decision);
        Task<FarmVisitDto> CreateVisitAsync(CreateVisitDto dto, Guid currentUserId, string? role);
    }
}
