using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class FarmTreatmentService : IFarmTreatmentService
    {
        private readonly IFarmTreatmentRepository _repository;

        public FarmTreatmentService(IFarmTreatmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<FarmTreatmentDto>> GetAllTreatmentsAsync()
        {
            var treatments = await _repository.GetAllAsync();
            return treatments.Select(t => new FarmTreatmentDto
            {
                Id = t.Id,
                Medication = t.Medication,
                Dose = t.Dose,
                WithdrawalPeriodDays = t.WithdrawalPeriodDays,
                EarTagNumber = t.Animal?.EarTagNumber ?? "Desconocido",
                VisitId = t.VisitId,
                ShareToken = t.ShareToken,
                VisitDate = t.Visit?.VisitDate ?? DateTime.MinValue,
                Observations = t.Observations
            });
        }

        public async Task<FarmTreatmentDto?> GetTreatmentByIdAsync(Guid id)
        {
            var t = await _repository.GetByIdAsync(id);
            if (t == null) return null;

            return new FarmTreatmentDto
            {
                Id = t.Id,
                Medication = t.Medication,
                Dose = t.Dose,
                WithdrawalPeriodDays = t.WithdrawalPeriodDays,
                EarTagNumber = t.Animal?.EarTagNumber ?? "Desconocido",
                VisitId = t.VisitId,
                ShareToken = t.ShareToken,
                VisitDate = t.Visit?.VisitDate ?? DateTime.MinValue,
                Observations = t.Observations
            };
        }

        public async Task<IEnumerable<FarmTreatmentDto>> GetTreatmentsByVisitIdAsync(Guid visitId)
        {
            var treatments = await _repository.GetByVisitIdAsync(visitId);
            return treatments.Select(t => new FarmTreatmentDto
            {
                Id = t.Id,
                Medication = t.Medication,
                Dose = t.Dose,
                WithdrawalPeriodDays = t.WithdrawalPeriodDays,
                EarTagNumber = t.Animal?.EarTagNumber ?? "Desconocido",
                VisitId = t.VisitId,
                ShareToken = t.ShareToken,
                VisitDate = t.Visit?.VisitDate ?? DateTime.MinValue,
                Observations = t.Observations
            });
        }

        public async Task<FarmTreatmentDto?> GetTreatmentByShareTokenAsync(Guid shareToken)
        {
            return await _repository.GetTreatmentByShareTokenAsync(shareToken);
        }

        public async Task<bool> AddTreatmentAsync(FarmTreatmentDto dto)
        {
            var treatmentId = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
            var visitId = dto.VisitId == Guid.Empty ? Guid.NewGuid() : dto.VisitId;

            var treatment = new FarmTreatment
            {
                Id = treatmentId,
                VisitId = visitId,
                Medication = dto.Medication,
                Dose = dto.Dose,
                WithdrawalPeriodDays = dto.WithdrawalPeriodDays,
                Observations = dto.Observations,
                ShareToken = Guid.NewGuid()
            };

            return await _repository.AddTreatmentAsync(treatment, dto.EarTagNumber, dto.FarmId, dto.VeterinarianId, dto.VisitDate);
        }
    }
}