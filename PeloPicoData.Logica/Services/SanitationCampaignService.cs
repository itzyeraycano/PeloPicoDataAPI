using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class SanitationCampaignService : ISanitationCampaignService
    {
        private readonly ISanitationCampaignRepository _repository;

        public SanitationCampaignService(ISanitationCampaignRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SanitationCampaignDto>> GetAllCampaignsAsync()
        {
            var campaigns = await _repository.GetAllAsync();
            return campaigns.Select(c => new SanitationCampaignDto
            {
                Id = c.Id,
                CampaignType = c.CampaignType,
                OverallResult = c.OverallResult,
                VisitId = c.VisitId,
                ShareToken = c.ShareToken,
                VisitDate = c.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = c.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            });
        }

        public async Task<SanitationCampaignDto?> GetCampaignByIdAsync(Guid id)
        {
            var campaign = await _repository.GetByIdAsync(id);
            if (campaign == null) return null;

            return new SanitationCampaignDto
            {
                Id = campaign.Id,
                CampaignType = campaign.CampaignType,
                OverallResult = campaign.OverallResult,
                VisitId = campaign.VisitId,
                ShareToken = campaign.ShareToken,
                VisitDate = campaign.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = campaign.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            };
        }

        public async Task<IEnumerable<SanitationCampaignDto>> GetCampaignsByVisitIdAsync(Guid visitId)
        {
            var campaigns = await _repository.GetByVisitIdAsync(visitId);
            return campaigns.Select(c => new SanitationCampaignDto
            {
                Id = c.Id,
                CampaignType = c.CampaignType,
                OverallResult = c.OverallResult,
                VisitId = c.VisitId,
                ShareToken = c.ShareToken,
                VisitDate = c.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = c.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            });
        }

        public async Task<SanitationCampaignDto?> GetCampaignByShareTokenAsync(Guid shareToken)
        {
            return await _repository.GetCampaignByShareTokenAsync(shareToken);
        }

        public async Task<SanitationCampaignDto> ProcessSanitationExcelAsync(Stream excelStream, Guid farmId, Guid veterinarianId)
        {
            var rows = MiniExcelLibs.MiniExcel.Query(excelStream, useHeaderRow: true)
                .Cast<IDictionary<string, object>>()
                .ToList();

            if (!rows.Any())
            {
                throw new InvalidOperationException("El archivo Excel está vacío.");
            }

            var firstRow = rows.First();

            var colCampana = firstRow.Keys.FirstOrDefault(k => k.Contains("Campa", StringComparison.OrdinalIgnoreCase));
            var colGlobal = firstRow.Keys.FirstOrDefault(k => k.Contains("Global", StringComparison.OrdinalIgnoreCase));
            var colCrotal = firstRow.Keys.FirstOrDefault(k => k.Contains("Crotal", StringComparison.OrdinalIgnoreCase));
            var colAnimalResult = firstRow.Keys.FirstOrDefault(k => k.Contains("Resultado", StringComparison.OrdinalIgnoreCase) && !k.Contains("Global", StringComparison.OrdinalIgnoreCase));

            if (colCampana == null || colGlobal == null || colCrotal == null || colAnimalResult == null)
            {
                var columnasDetectadas = string.Join(" | ", firstRow.Keys);
                throw new FormatException($"Error de formato. Columnas que he logrado leer: [{columnasDetectadas}]. Comprueba que el archivo no esté todo en una sola celda.");
            }

            var campaignType = firstRow[colCampana]?.ToString() ?? "Desconocida";
            var positiveAnimals = new List<string>();

            foreach (var row in rows)
            {
                var valorCrotal = row[colCrotal]?.ToString();
                var valorResultado = row[colAnimalResult]?.ToString();

                if (!string.IsNullOrWhiteSpace(valorCrotal) &&
                    !string.IsNullOrWhiteSpace(valorResultado) &&
                    valorResultado.Trim().Equals("Positivo", StringComparison.OrdinalIgnoreCase))
                {
                    positiveAnimals.Add(valorCrotal.Trim());
                }
            }

            var overallResult = positiveAnimals.Any() ? "Positivo" : "Negativo";

            var resultDto = new SanitationCampaignDto
            {
                Id = Guid.NewGuid(),
                VisitId = Guid.NewGuid(),
                FarmId = farmId,
                VeterinarianId = veterinarianId,
                CampaignType = campaignType,
                OverallResult = overallResult,
                VisitDate = DateTime.UtcNow,
                ShareToken = t.ShareToken,
                PositiveAnimals = positiveAnimals
            };

            return await Task.FromResult(resultDto);
        }

        public async Task<bool> AddSanitationAsync(SanitationCampaignDto dto)
        {
            var campaignId = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
            var visitId = dto.VisitId == Guid.Empty ? Guid.NewGuid() : dto.VisitId;

            var newCampaign = new SanitationCampaign
            {
                Id = campaignId,
                CampaignType = dto.CampaignType,
                OverallResult = dto.OverallResult,
                VisitId = visitId,
                ShareToken = Guid.NewGuid()
            };

            return await _repository.AddSanitationAsync(newCampaign, dto.PositiveAnimals, dto.FarmId, dto.VeterinarianId);
        }
    }
}