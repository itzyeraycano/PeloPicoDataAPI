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
        Task<SanitationCampaignDto> ProcessSanitationExcelAsync(Stream excelStream);
        Task<bool> AddSanitationAsync(SanitationCampaignDto dto);
    }
}