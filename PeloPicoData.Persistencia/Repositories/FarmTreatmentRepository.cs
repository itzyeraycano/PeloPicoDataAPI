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
    }
}