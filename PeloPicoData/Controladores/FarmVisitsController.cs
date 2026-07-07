using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FarmVisitsController : ControllerBase
    {
        private readonly IFarmVisitService _visitService;

        public FarmVisitsController(IFarmVisitService visitService)
        {
            _visitService = visitService;
        }

        [HttpGet("{farmId:guid}")]
        [Authorize(Roles = "Rancher, Vet")]
        public async Task<IActionResult> GetVisitsByFarm(Guid farmId)
        {
            var visits = await _visitService.GetVisitsByFarmIdAsync(farmId);
            return Ok(visits);
        }

        [HttpPost]
        [Authorize(Roles = "Rancher,Vet")]
        public async Task<IActionResult> CreateVisit([FromBody] CreateVisitDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!Guid.TryParse(userIdStr, out var currentUserId)) return Unauthorized();

            var visit = await _visitService.CreateVisitAsync(dto, currentUserId, role);
            return Ok(visit);
        }
    }
}