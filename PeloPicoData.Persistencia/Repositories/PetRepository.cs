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
    public class PetRepository : IPetRepository
    {
        private readonly ApplicationDbContext _context;

        public PetRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Pet> GetByIdAsync(Guid id)
        {
            return await _context.Pets
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Pet>> GetAllAsync()
        {
            return await _context.Pets
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<List<Pet>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Pets
                    .Include(p => p.User)
                    .Where(p => p.UserId == userId)
                    .ToListAsync();
        }

        public async Task AddAsync(Pet pet)
        {
            await _context.Pets.AddAsync(pet);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pet pet)
        {
            _context.Pets.Update(pet);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();
            }
        }
    }
}