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
            var columnasExcel = MiniExcelLibs.MiniExcel.GetColumns(excelStream).ToList();
            var columnasRequeridas = new List<string>
    {
        "Tipo de Campaña", "Resultado Global", "Crotal del Animal", "Resultado Animal"
    };

            var columnasFaltantes = columnasRequeridas.Except(columnasExcel).ToList();
            if (columnasFaltantes.Any())
            {
                throw new FormatException($"El formato del Excel no es correcto. Faltan las columnas: {string.Join(", ", columnasFaltantes)}");
            }

            excelStream.Position = 0;

            var rows = MiniExcelLibs.MiniExcel.Query<SanitationExcelRowDto>(excelStream).ToList();

            if (!rows.Any())
            {
                throw new InvalidOperationException("El archivo Excel está vacío.");
            }

            var firstRow = rows.First();
            var campaignType = firstRow.CampaignType ?? "Desconocida";
            var overallResult = firstRow.OverallResult ?? "Pendiente";

            var positiveAnimals = new List<string>();

            foreach (var row in rows)
            {
                if (!string.IsNullOrWhiteSpace(row.EarTagNumber) &&
                    !string.IsNullOrWhiteSpace(row.AnimalResult) &&
                    row.AnimalResult.Trim().Equals("Positivo", StringComparison.OrdinalIgnoreCase))
                {
                    positiveAnimals.Add(row.EarTagNumber.Trim());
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