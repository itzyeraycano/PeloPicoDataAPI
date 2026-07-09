using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistencia.Context;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistencia.Repositories
{
    public class FarmRepository : IFarmRepository
    {
        private readonly ApplicationDbContext _context;

        public FarmRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Farm> GetByIdAsync(Guid id)
        {
            return await _context.Farms
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<List<Farm>> GetAllAsync()
        {
            return await _context.Farms
                .Include(f => f.User)
                .ToListAsync();
        }

        public async Task<List<Farm>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Farms
                .Include(p => p.User)
                .Where(f => f.UserId == userId)
                .ToListAsync();
        }
        public async Task AddAsync(Farm farm)
        {
            await _context.Farms.AddAsync(farm);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Farm farm)
        {
            _context.Farms.Update(farm);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var farm = await _context.Farms.FindAsync(id);
            if (farm != null)
            {
                _context.Farms.Remove(farm);
                await _context.SaveChangesAsync();
            }
        }
    }
}