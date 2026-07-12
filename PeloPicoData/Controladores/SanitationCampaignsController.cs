using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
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
            return Ok(campaign);
        }

        [HttpGet("visit/{visitId:guid}")]
        public async Task<IActionResult> GetByVisitId(Guid visitId)
        {
            var campaigns = await _sanitationCampaignService.GetCampaignsByVisitIdAsync(visitId);
            return Ok(campaigns);
        }

        [HttpPost("visit/{visitId}/import")]
        public async Task<IActionResult> ImportSanitationExcel(Guid visitId, IFormFile file)
        {
            using var stream = file.OpenReadStream();
            var columnasExcel = MiniExcel.GetColumns(stream).ToList();
            var columnasRequeridas = new List<string>
            {
                "Tipo de Campaña", "Resultado Global", "Crotal del Animal", "Resultado Animal"
            };

            var columnasFaltantes = columnasRequeridas.Except(columnasExcel).ToList();

            if (columnasFaltantes.Any())
            {
                return BadRequest(new
                {
                    mensaje = "El formato del Excel no es correcto. Faltan las siguientes columnas exactas:",
                    columnasFaltantes = columnasFaltantes
                });
            }

            stream.Position = 0;

            var result = await _sanitationCampaignService.ProcessSanitationExcelAsync(visitId, stream);
            return Ok(result);
        }
    }
}