using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.DTOs;

namespace PeloPicoData.Logic.Services
{
    public interface ISanitationCampaignService
    {
        Task<IEnumerable<SanitationCampaignDto>> GetAllCampaignsAsync();
        Task<SanitationCampaignDto?> GetCampaignByIdAsync(Guid id);
        Task<IEnumerable<SanitationCampaignDto>> GetCampaignsByVisitIdAsync(Guid visitId);
        Task<SanitationCampaignDto?> GetCampaignByShareTokenAsync(Guid shareToken);
        Task<SanitationCampaignDto> ProcessSanitationExcelAsync(Stream excelStream, Guid farmId, Guid veterinarianId);
        Task<bool> AddSanitationAsync(SanitationCampaignDto dto);
    }
}