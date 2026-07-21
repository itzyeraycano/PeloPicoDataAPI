using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistencia.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class SanitationCampaignRepository : ISanitationCampaignRepository
    {
        private readonly ApplicationDbContext _context;

        public SanitationCampaignRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SanitationCampaign>> GetAllAsync()
        {
            return await _context.SanitationCampaigns
                .Include(s => s.Visit)
                .Include(s => s.PositiveAnimals)
                    .ThenInclude(pa => pa.Animal) 
                .ToListAsync();
        }

        public async Task<SanitationCampaignDto?> GetByIdAsync(Guid id)
        {
            var campaign = await _context.SanitationCampaigns
                .FirstOrDefaultAsync(c => c.Id == id);

            if (campaign == null)
            {
                return null;
            }

            var visit = await _context.FarmVisits
                .FirstOrDefaultAsync(v => v.Id == campaign.VisitId);

            var positiveEarTags = await (from pa in _context.PositiveAnimals
                                         join a in _context.FarmAnimals on pa.AnimalId equals a.Id
                                         where pa.SanitationCampaignId == campaign.Id
                                         select a.EarTagNumber).ToListAsync();

            return new SanitationCampaignDto
            {
                Id = campaign.Id,
                CampaignType = campaign.CampaignType,
                OverallResult = campaign.OverallResult,
                VisitId = campaign.VisitId,
                VisitDate = visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = positiveEarTags,
                ShareToken = campaign.ShareToken,
                FarmId = visit?.FarmId ?? Guid.Empty,
                VeterinarianId = visit?.VeterinarianId ?? Guid.Empty
            };
        }

        public async Task<IEnumerable<SanitationCampaign>> GetByVisitIdAsync(Guid visitId)
        {
            return await _context.SanitationCampaigns
                .Include(s => s.Visit)
                .Include(s => s.PositiveAnimals)
                    .ThenInclude(pa => pa.Animal) 
                .Where(s => s.VisitId == visitId)
                .ToListAsync();
        }

        public async Task<SanitationCampaignDto?> GetCampaignByShareTokenAsync(Guid shareToken)
        {
            var campaign = await _context.SanitationCampaigns
                .FirstOrDefaultAsync(c => c.ShareToken == shareToken);

            if (campaign == null)
            {
                return null;
            }

            var visit = await _context.FarmVisits
                .FirstOrDefaultAsync(v => v.Id == campaign.VisitId);

            var positiveEarTags = await (from pa in _context.PositiveAnimals
                                         join a in _context.FarmAnimals on pa.AnimalId equals a.Id
                                         where pa.SanitationCampaignId == campaign.Id
                                         select a.EarTagNumber).ToListAsync();

            return new SanitationCampaignDto
            {
                Id = campaign.Id,
                CampaignType = campaign.CampaignType,
                OverallResult = campaign.OverallResult,
                VisitId = campaign.VisitId,
                VisitDate = visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = positiveEarTags,
                ShareToken = campaign.ShareToken,
                FarmId = visit?.FarmId ?? Guid.Empty,
                VeterinarianId = visit?.VeterinarianId ?? Guid.Empty
            };
        }

        public async Task<bool> AddSanitationAsync(SanitationCampaign campaign, List<string> positiveEarTags, Guid farmId, Guid veterinarianId)
        {
            var temporaryVisit = new FarmVisit
            {
                Id = campaign.VisitId,
                VisitDate = DateTime.UtcNow,
                Reason = "Campaña de Saneamiento (Importada)",
                Status = "Completada",
                FarmId = farmId,
                VeterinarianId = veterinarianId
            };

            _context.FarmVisits.Add(temporaryVisit);
            _context.SanitationCampaigns.Add(campaign);

            if (positiveEarTags != null && positiveEarTags.Any())
            {
                var animals = await _context.FarmAnimals
                    .Where(a => positiveEarTags.Contains(a.EarTagNumber))
                    .ToListAsync();

                foreach (var animal in animals)
                {
                    var positiveAnimal = new PositiveAnimal
                    {
                        Id = Guid.NewGuid(),
                        SanitationCampaignId = campaign.Id,
                        AnimalId = animal.Id,
                    };

                    _context.PositiveAnimals.Add(positiveAnimal);
                }
            }

            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}