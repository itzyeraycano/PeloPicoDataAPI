using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistencia.Context;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Repositories
{
    public class MedicalRecordRepository : IMedicalRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public MedicalRecordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<MedicalRecord> GetByIdAsync(Guid id)
        {
            return await _context.MedicalRecords.FindAsync(id);
        }

        public async Task<List<MedicalRecord>> GetAllAsync()
        {
            return await _context.MedicalRecords.ToListAsync();
        }

        public async Task<List<MedicalRecord>> GetByPetIdAsync(Guid petId)
        {
            return await _context.MedicalRecords.Where(m => m.PetId == petId).ToListAsync();
        }

        public async Task<List<MedicalRecord>> GetByVeterinarianIdAsync(Guid veterinarianId)
        {
            return await _context.MedicalRecords.Where(m => m.VeterinarianId == veterinarianId).ToListAsync();
        }

        public async Task AddAsync(MedicalRecord record)
        {
            await _context.MedicalRecords.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(MedicalRecord record)
        {
            _context.MedicalRecords.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var record = await _context.MedicalRecords.FindAsync(id);
            if (record != null)
            {
                _context.MedicalRecords.Remove(record);
                await _context.SaveChangesAsync();
            }
        }
    }
}