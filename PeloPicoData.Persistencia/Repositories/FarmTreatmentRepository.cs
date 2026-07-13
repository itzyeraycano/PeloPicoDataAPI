using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistencia.Context;

namespace PeloPicoData.Persistence.Repositories
{
    public class FarmTreatmentRepository : IFarmTreatmentRepository
    {
        private readonly ApplicationDbContext _context;

        public FarmTreatmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FarmTreatment>> GetAllAsync()
        {
            return await _context.FarmTreatments
                .Include(t => t.Visit)
                .Include(t => t.Animal)
                .ToListAsync();
        }

        public async Task<FarmTreatment?> GetByIdAsync(Guid id)
        {
            return await _context.FarmTreatments
                .Include(t => t.Visit)
                .Include(t => t.Animal)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<FarmTreatment>> GetByVisitIdAsync(Guid visitId)
        {
            return await _context.FarmTreatments
                .Include(t => t.Visit)
                .Include(t => t.Animal)
                .Where(t => t.VisitId == visitId)
                .ToListAsync();
        }

        public async Task<bool> SaveTreatmentWithVisitAsync(FarmTreatment treatment, string earTagNumber, Guid farmId, Guid veterinarianId, DateTime visitDate)
        {
            var animal = await _context.FarmAnimals.FirstOrDefaultAsync(a => a.EarTagNumber == earTagNumber);

            if (animal == null)
            {
                return false;
            }

            treatment.AnimalId = animal.Id;

            var temporaryVisit = new FarmVisit
            {
                Id = treatment.VisitId,
                VisitDate = visitDate,
                Reason = "Tratamiento Veterinario",
                Status = "Completada",
                FarmId = farmId,
                VeterinarianId = veterinarianId
            };

            _context.FarmVisits.Add(temporaryVisit);
            _context.FarmTreatments.Add(treatment);

            var rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}