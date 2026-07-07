using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        private readonly ISanitationCampaignService _service;

        public SanitationCampaignsController(ISanitationCampaignService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var campaigns = await _service.GetAllCampaignsAsync();
            return Ok(campaigns);
        }
        
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var campaign = await _service.GetCampaignByIdAsync(id);
            if (campaign == null)
            {
                return NotFound(new { message = "Campaña de saneamiento no encontrada." });
            }
            return Ok(campaign);
        }

        [HttpGet("visit/{visitId:guid}")]
        public async Task<IActionResult> GetByVisitId(Guid visitId)
        {
            var campaigns = await _service.GetCampaignsByVisitIdAsync(visitId);
            return Ok(campaigns);
        }
    }
}