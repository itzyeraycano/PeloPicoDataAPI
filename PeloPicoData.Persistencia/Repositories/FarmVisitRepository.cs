using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistence.Interfaces;
using PeloPicoData.Persistencia.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class FarmVisitRepository : IFarmVisitRepository
    {
        private readonly ApplicationDbContext _context;

        public FarmVisitRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<FarmVisit>> GetByFarmIdAsync(Guid farmId)
        {
            return await _context.FarmVisits
                .Include(v => v.Veterinarian)
                .Where(v => v.FarmId == farmId)
                .OrderByDescending(v => v.VisitDate)
                .ToListAsync();
        }
        public async Task<IEnumerable<FarmVisit>> GetByVeterinarianIdAsync(Guid vetId)
        {
            return await _context.FarmVisits
                .Include(v => v.Farm)
                .Where(v => v.VeterinarianId == vetId)
                .ToListAsync();
        }
        public async Task<IEnumerable<FarmVisit>> GetPendingAsync()
        {
            return await _context.FarmVisits
                .Include(v => v.Farm)
                .Where(v => v.Status == "Pendiente" && v.VeterinarianId == null)
                .ToListAsync();
        }
        public async Task<FarmVisit?> GetByIdAsync(Guid id)
        {
            return await _context.FarmVisits
                .Include(v => v.Farm)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
        public async Task UpdateAsync(FarmVisit visit)
        {
            _context.FarmVisits.Update(visit);
            await _context.SaveChangesAsync();
        }
        public async Task<FarmVisit> AddAsync(FarmVisit visit)
        {
            await _context.FarmVisits.AddAsync(visit);
            await _context.SaveChangesAsync();
            return visit;
        }
        public async Task DeleteAsync(FarmVisit visit)
        {
            _context.FarmVisits.Remove(visit);
            await _context.SaveChangesAsync();
        }
    }
}