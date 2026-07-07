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
    public class FarmTreatmentsController : ControllerBase
    {
        private readonly IFarmTreatmentService _service;

        public FarmTreatmentsController(IFarmTreatmentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var treatments = await _service.GetAllTreatmentsAsync();
            return Ok(treatments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var treatment = await _service.GetTreatmentByIdAsync(id);
            if (treatment == null)
            {
                return NotFound(new { message = "Tratamiento no encontrado." });
            }
            return Ok(treatment);
        }

        [HttpGet("visit/{visitId}")]
        public async Task<IActionResult> GetByVisitId(Guid visitId)
        {
            var treatments = await _service.GetTreatmentsByVisitIdAsync(visitId);
            return Ok(treatments);
        }
    }
}