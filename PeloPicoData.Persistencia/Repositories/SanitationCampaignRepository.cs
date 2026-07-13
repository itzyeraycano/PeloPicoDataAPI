using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistencia.Context;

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

        public async Task<SanitationCampaign?> GetByIdAsync(Guid id)
        {
            return await _context.SanitationCampaigns
                .Include(s => s.Visit)
                .Include(s => s.PositiveAnimals)
                    .ThenInclude(pa => pa.Animal) 
                .FirstOrDefaultAsync(s => s.Id == id);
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