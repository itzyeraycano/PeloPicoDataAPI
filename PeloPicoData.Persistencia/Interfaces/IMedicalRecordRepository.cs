using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistencia.Interfaces
{
    public interface IMedicalRecordRepository
    {
        Task<MedicalRecord> GetByIdAsync(Guid id);
        Task<List<MedicalRecord>> GetAllAsync();
        Task<List<MedicalRecord>> GetByPetIdAsync(Guid petId);
        Task<List<MedicalRecord>> GetByVeterinarianIdAsync(Guid veterinarianId);
        Task AddAsync(MedicalRecord record);
        Task UpdateAsync(MedicalRecord record);
        Task DeleteAsync(Guid id);
    }
}