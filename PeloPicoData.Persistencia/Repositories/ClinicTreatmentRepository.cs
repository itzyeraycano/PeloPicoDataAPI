using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistencia.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class ClinicTreatmentRepository : IClinicTreatmentRepository
    {
        private readonly ApplicationDbContext _context;

        public ClinicTreatmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClinicTreatment>> GetByPetIdAsync(Guid petId)
        {
            return await _context.ClinicTreatments
                .Include(t => t.MedicalRecord)
                .Where(t => t.MedicalRecord.PetId == petId)
                .OrderByDescending(t => t.MedicalRecord.Date)
                .ToListAsync();
        }
        public async Task<ClinicTreatment> AddAsync(ClinicTreatment treatment)
        {
            await _context.ClinicTreatments.AddAsync(treatment);
            await _context.SaveChangesAsync();
            return treatment;
        }
    }
}