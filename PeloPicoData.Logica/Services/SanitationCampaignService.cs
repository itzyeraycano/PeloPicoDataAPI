using MiniExcelLibs;
using PeloPicoData.Core.DTOs;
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
                VisitDate = c.Visit?.VisitDate ?? DateTime.MinValue,
                PositiveAnimals = c.PositiveAnimals?.Select(p => p.Animal?.EarTagNumber ?? "Desconocido").ToList() ?? new List<string>()
            });
        }
        public async Task<SanitationCampaignDto> ProcessSanitationExcelAsync(Stream excelStream)
        {
            // Leemos las filas como diccionarios dinámicos (Clave = Nombre columna, Valor = Celda)
            var rows = MiniExcelLibs.MiniExcel.Query(excelStream, useHeaderRow: true)
                .Cast<IDictionary<string, object>>()
                .ToList();

            if (!rows.Any())
            {
                throw new InvalidOperationException("El archivo Excel está vacío.");
            }

            // Buscamos dinámicamente cómo se llaman las columnas en este Excel real
            var firstRow = rows.First();

            var colCampana = firstRow.Keys.FirstOrDefault(k => k.Contains("Campaña", StringComparison.OrdinalIgnoreCase));
            var colGlobal = firstRow.Keys.FirstOrDefault(k => k.Contains("Global", StringComparison.OrdinalIgnoreCase));
            var colCrotal = firstRow.Keys.FirstOrDefault(k => k.Contains("Crotal", StringComparison.OrdinalIgnoreCase));
            var colAnimalResult = firstRow.Keys.FirstOrDefault(k => k.Contains("Resultado", StringComparison.OrdinalIgnoreCase) && k.Contains("Animal", StringComparison.OrdinalIgnoreCase));

            // Si falta alguna columna vital, lanzamos el error
            if (colCampana == null || colGlobal == null || colCrotal == null || colAnimalResult == null)
            {
                throw new FormatException("El formato del Excel no es correcto. Asegúrate de incluir las columnas: Tipo de Campaña, Resultado Global, Crotal del Animal y Resultado Animal.");
            }

            var campaignType = firstRow[colCampana]?.ToString() ?? "Desconocida";
            var overallResult = firstRow[colGlobal]?.ToString() ?? "Pendiente";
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

            var resultDto = new SanitationCampaignDto
            {
                Id = Guid.NewGuid(),
                VisitId = Guid.NewGuid(),
                CampaignType = campaignType,
                OverallResult = overallResult,
                VisitDate = DateTime.UtcNow,
                PositiveAnimals = positiveAnimals
            };

            return await Task.FromResult(resultDto);
        }
    }
}