using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Services;
using System;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class SanitationCampaignsController : ControllerBase
    {
        private readonly ISanitationCampaignService _sanitationCampaignService;

        public SanitationCampaignsController(ISanitationCampaignService sanitationCampaignService)
        {
            _sanitationCampaignService = sanitationCampaignService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var campaigns = await _sanitationCampaignService.GetAllCampaignsAsync();
            return Ok(campaigns);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var campaign = await _sanitationCampaignService.GetCampaignByIdAsync(id);

            if (campaign == null)
            {
                return NotFound(new { message = "Campaña de saneamiento no encontrada." });
            }

            return Ok(new
            {
                id = campaign.Id,
                campaignType = campaign.CampaignType,
                result = campaign.OverallResult,
                date = campaign.VisitDate,
                positiveCrotals = campaign.PositiveAnimals,
                shareToken = campaign.ShareToken
            });
        }

        [HttpGet("visit/{visitId:guid}")]
        public async Task<IActionResult> GetByVisitId(Guid visitId)
        {
            var campaigns = await _sanitationCampaignService.GetCampaignsByVisitIdAsync(visitId);
            return Ok(campaigns);
        }

        [AllowAnonymous]
        [HttpGet("shared/{token}")]
        public async Task<IActionResult> GetSharedTreatment(Guid token)
        {
            try
            {
                var result = await _sanitationCampaignService.GetCampaignByShareTokenAsync(token);

                if (result == null)
                {
                    return NotFound(new { error = "El reporte de saneamiento no existe o el enlace no es válido." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("import/{farmId}/{veterinarianId}")]
        public async Task<IActionResult> ImportSanitationExcel(Guid farmId, Guid veterinarianId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No se ha subido ningún archivo válido." });
            }

            if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) &&
                !file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { error = "El archivo debe tener formato .xlsx o .csv" });
            }

            try
            {
                using var stream = file.OpenReadStream();
                var result = await _sanitationCampaignService.ProcessSanitationExcelAsync(stream, farmId, veterinarianId);
                return Ok(result);
            }
            catch (FormatException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno al procesar el Excel: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveSanitationCampaign([FromBody] SanitationCampaignDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { error = "Los datos del saneamiento no son válidos." });
            }

            try
            {
                var isSaved = await _sanitationCampaignService.AddSanitationAsync(dto);

                if (!isSaved)
                {
                    return StatusCode(500, new { error = "No se pudo guardar el saneamiento en la base de datos." });
                }

                return Ok(new { mensaje = "Saneamiento y animales positivos registrados correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno al guardar el saneamiento: {ex.Message}" });
            }
        }
    }
}