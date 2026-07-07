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
    public class PetVaccineRepository : IPetVaccineRepository
    {
        private readonly ApplicationDbContext _context;

        public PetVaccineRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PetVaccine>> GetByPetIdAsync(Guid petId)
        {
            return await _context.PetVaccines
                .Include(v => v.MedicalRecord)
                .Where(v => v.MedicalRecord.PetId == petId)
                .OrderByDescending(v => v.MedicalRecord.Date)
                .ToListAsync();
        }
        public async Task<PetVaccine> AddAsync(PetVaccine vaccine)
        {
            await _context.PetVaccines.AddAsync(vaccine);
            await _context.SaveChangesAsync();
            return vaccine;
        }
    }
}