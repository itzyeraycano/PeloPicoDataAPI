using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly IMedicalRecordRepository _recordRepository;
        private readonly IPetVaccineRepository _petVaccineRepository;
        private readonly IClinicTreatmentRepository _clinicTreatmentRepository;

        public MedicalRecordService(IMedicalRecordRepository recordRepository, IPetVaccineRepository petVaccineRepository, IClinicTreatmentRepository clinicTreatmentRepository)
        {
            _recordRepository = recordRepository;
            _petVaccineRepository = petVaccineRepository;
            _clinicTreatmentRepository = clinicTreatmentRepository;
        }

        public async Task<MedicalRecordDto?> GetByIdAsync(Guid id)
        {
            var record = await _recordRepository.GetByIdAsync(id);
            if (record == null) return null;

            return new MedicalRecordDto
            {
                Id = record.Id,
                RecordDate = record.Date,
                Diagnosis = record.Diagnosis,
                PetId = record.PetId,
                VeterinarianId = record.VeterinarianId
            };
        }

        public async Task<List<MedicalRecordDto>> GetAllAsync()
        {
            var records = await _recordRepository.GetAllAsync();
            return records.Select(r => new MedicalRecordDto
            {
                Id = r.Id,
                RecordDate = r.Date,
                Diagnosis = r.Diagnosis,
                PetId = r.PetId,
                VeterinarianId = r.VeterinarianId
            }).ToList();
        }

        public async Task<List<MedicalRecordDto>> GetByPetIdAsync(Guid petId)
        {
            var records = await _recordRepository.GetByPetIdAsync(petId);
            return records.Select(r => new MedicalRecordDto
            {
                Id = r.Id,
                RecordDate = r.Date,
                Diagnosis = r.Diagnosis,
                PetId = r.PetId,
                VeterinarianId = r.VeterinarianId
            }).ToList();
        }

        public async Task<List<MedicalRecordDto>> GetByVeterinarianIdAsync(Guid veterinarianId)
        {
            var records = await _recordRepository.GetByVeterinarianIdAsync(veterinarianId);
            return records.Select(r => new MedicalRecordDto
            {
                Id = r.Id,
                RecordDate = r.Date,
                Diagnosis = r.Diagnosis,
                PetId = r.PetId,
                VeterinarianId = r.VeterinarianId
            }).ToList();
        }

        public async Task<MedicalRecordDto> CreateAsync(MedicalRecordDto recordDto)
        {
            var record = new MedicalRecord
            {
                Id = Guid.NewGuid(),
                Date = recordDto.RecordDate,
                Diagnosis = recordDto.Diagnosis,
                PetId = recordDto.PetId,
                VeterinarianId = recordDto.VeterinarianId
            };

            await _recordRepository.AddAsync(record);
            recordDto.Id = record.Id;
            return recordDto;
        }

        public async Task UpdateAsync(MedicalRecordDto recordDto)
        {
            var record = new MedicalRecord
            {
                Id = recordDto.Id,
                Date = recordDto.RecordDate,
                Diagnosis = recordDto.Diagnosis,
                PetId = recordDto.PetId,
                VeterinarianId = recordDto.VeterinarianId
            };

            await _recordRepository.UpdateAsync(record);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _recordRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<VaccineDto>> GetVaccinesByPetIdAsync(Guid petId)
        {
            var vaccines = await _petVaccineRepository.GetByPetIdAsync(petId);

            return vaccines.Select(v => new VaccineDto
            {
                Id = v.Id,
                Date = v.MedicalRecord.Date,
                VaccineName = v.VaccineName,
                BatchNumber = v.BatchNumber,
                NextDoseDate = v.NextDoseDate
            }).ToList();
        }

        public async Task<IEnumerable<ClinicTreatmentDto>> GetTreatmentsByPetIdAsync(Guid petId)
        {
            var treatments = await _clinicTreatmentRepository.GetByPetIdAsync(petId);

            return treatments.Select(t => new ClinicTreatmentDto
            {
                Id = t.Id,
                Medication = t.Medication,
                Dose = t.Dose,
                Observations = t.Observations,
                Date = t.MedicalRecord.Date,
                MedicalRecordId = t.MedicalRecordId
            }).ToList();
        }


        public async Task<MedicalRecordDto> CreateWithTreatmentAsync(ClinicTreatmentDto treatmentDto, Guid petId, string diagnosis, Guid veterinarianId)
        {
            var record = new MedicalRecord
            {
                Id = Guid.NewGuid(),
                Date = DateTime.UtcNow,
                Diagnosis = diagnosis,
                PetId = petId,
                VeterinarianId = veterinarianId
            };

            await _recordRepository.AddAsync(record);

            if (treatmentDto != null && (!string.IsNullOrWhiteSpace(treatmentDto.Medication) || !string.IsNullOrWhiteSpace(treatmentDto.Dose)))
            {
                var treatment = new ClinicTreatment
                {
                    Id = Guid.NewGuid(),
                    Medication = treatmentDto.Medication ?? string.Empty,
                    Dose = treatmentDto.Dose ?? string.Empty,
                    Observations = treatmentDto.Observations ?? string.Empty,
                    MedicalRecordId = record.Id
                };

                await _clinicTreatmentRepository.AddAsync(treatment);
            }

            return new MedicalRecordDto
            {
                Id = record.Id,
                RecordDate = record.Date,
                Diagnosis = record.Diagnosis,
                PetId = record.PetId,
                VeterinarianId = record.VeterinarianId
            };
        }

        public async Task<MedicalRecordDto> CreateWithVaccineAsync(VaccineDto vaccineDto, Guid petId, string diagnosis, Guid veterinarianId)
        {
            var record = new MedicalRecord
            {
                Id = Guid.NewGuid(),
                Date = DateTime.UtcNow,
                Diagnosis = diagnosis,
                PetId = petId,
                VeterinarianId = veterinarianId
            };

            await _recordRepository.AddAsync(record);

            if (vaccineDto != null && !string.IsNullOrWhiteSpace(vaccineDto.VaccineName))
            {
                var vaccine = new PetVaccine
                {
                    Id = Guid.NewGuid(),
                    VaccineName = vaccineDto.VaccineName,
                    BatchNumber = vaccineDto.BatchNumber,
                    NextDoseDate = vaccineDto.NextDoseDate.GetValueOrDefault(),
                    MedicalRecordId = record.Id
                };

                await _petVaccineRepository.AddAsync(vaccine);
            }

            return new MedicalRecordDto
            {
                Id = record.Id,
                RecordDate = record.Date,
                Diagnosis = record.Diagnosis,
                PetId = record.PetId,
                VeterinarianId = record.VeterinarianId
            };
        }
    }
}