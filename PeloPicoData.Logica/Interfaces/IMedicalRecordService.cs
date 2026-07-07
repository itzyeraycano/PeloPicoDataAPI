using PeloPicoData.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<MedicalRecordDto?> GetByIdAsync(Guid id);
        Task<List<MedicalRecordDto>> GetAllAsync();
        Task<List<MedicalRecordDto>> GetByPetIdAsync(Guid petId);
        Task<List<MedicalRecordDto>> GetByVeterinarianIdAsync(Guid veterinarianId);
        Task<IEnumerable<VaccineDto>> GetVaccinesByPetIdAsync(Guid petId);
        Task<IEnumerable<ClinicTreatmentDto>> GetTreatmentsByPetIdAsync(Guid petId);
        Task<MedicalRecordDto> CreateAsync(MedicalRecordDto recordDto);
        Task UpdateAsync(MedicalRecordDto recordDto);
        Task DeleteAsync(Guid id);

        Task<MedicalRecordDto> CreateWithTreatmentAsync(ClinicTreatmentDto treatmentDto, Guid petId, string diagnosis, Guid veterinarianId);
        Task<MedicalRecordDto> CreateWithVaccineAsync(VaccineDto vaccineDto, Guid petId, string diagnosis, Guid veterinarianId);
    }
}