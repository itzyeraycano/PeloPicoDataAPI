using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public interface ISanitationCampaignRepository
    {
        Task<IEnumerable<SanitationCampaign>> GetAllAsync();
        Task<SanitationCampaignDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<SanitationCampaign>> GetByVisitIdAsync(Guid visitId);
        Task<SanitationCampaignDto?> GetCampaignByShareTokenAsync(Guid shareToken);
        Task<bool> AddSanitationAsync(SanitationCampaign campaign, List<string> positiveEarTags, Guid farmId, Guid veterinarianId);
    }
}