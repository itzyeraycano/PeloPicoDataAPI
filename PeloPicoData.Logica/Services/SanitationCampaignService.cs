using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Persistence.Repositories;

namespace PeloPicoData.Logic.Services
{
    public class SanitationCampaignService : ISanitationCampaignService
    {
        private readonly ISanitationCampaignRepository _repository;

        public SanitationCampaignService(ISanitationCampaignRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SanitationCampaignDto>> GetAllCampaignsAsync()
        {
            var campaigns = await _repository.GetAllAsync();
            return campaigns.Select(c => new SanitationCampaignDto
            {
                Id = c.Id,
                CampaignType = c.CampaignType,
                OverallResult = c.OverallResult,
                VisitId = c.VisitId,
                VisitDate = c.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = c.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            });
        }

        public async Task<SanitationCampaignDto?> GetCampaignByIdAsync(Guid id)
        {
            var campaign = await _repository.GetByIdAsync(id);
            if (campaign == null) return null;

            return new SanitationCampaignDto
            {
                Id = campaign.Id,
                CampaignType = campaign.CampaignType,
                OverallResult = campaign.OverallResult,
                VisitId = campaign.VisitId,
                VisitDate = campaign.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = campaign.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            };
        }

        public async Task<IEnumerable<SanitationCampaignDto>> GetCampaignsByVisitIdAsync(Guid visitId)
        {
            var campaigns = await _repository.GetByVisitIdAsync(visitId);
            return campaigns.Select(c => new SanitationCampaignDto
            {
                Id = c.Id,
                CampaignType = c.CampaignType,
                OverallResult = c.OverallResult,
                VisitId = c.VisitId,
                VisitDate = c.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = c.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            });
        }
    }
}