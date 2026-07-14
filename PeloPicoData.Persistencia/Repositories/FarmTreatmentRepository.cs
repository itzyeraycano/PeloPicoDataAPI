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

        public async Task<FarmTreatmentDto?> GetTreatmentByShareTokenAsync(Guid shareToken)
        {
            var treatment = await _context.FarmTreatments
                .FirstOrDefaultAsync(t => t.ShareToken == shareToken);

            if (treatment == null)
            {
                return null;
            }

            var visit = await _context.FarmVisits
                .FirstOrDefaultAsync(v => v.Id == treatment.VisitId);

            var animal = await _context.FarmAnimals
                .FirstOrDefaultAsync(a => a.Id == treatment.AnimalId);

            return new FarmTreatmentDto
            {
                Id = treatment.Id,
                Medication = treatment.Medication,
                Dose = treatment.Dose,
                WithdrawalPeriodDays = treatment.WithdrawalPeriodDays,
                EarTagNumber = animal?.EarTagNumber ?? string.Empty,
                VisitId = treatment.VisitId,
                VisitDate = visit?.VisitDate ?? DateTime.MinValue,
                Observations = treatment.Observations,
                ShareToken = treatment.ShareToken,
                FarmId = visit?.FarmId ?? Guid.Empty,
                VeterinarianId = visit?.VeterinarianId ?? Guid.Empty
            };
        }

        public async Task<bool> AddTreatmentAsync(FarmTreatment treatment, string earTagNumber, Guid farmId, Guid veterinarianId, DateTime visitDate)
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