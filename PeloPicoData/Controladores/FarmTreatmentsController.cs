using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Services;
using System;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FarmTreatmentsController : ControllerBase
    {
        private readonly IFarmTreatmentService _farmTreatmentService;

        public FarmTreatmentsController(IFarmTreatmentService farmTreatmentService)
        {
            _farmTreatmentService = farmTreatmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var treatments = await _farmTreatmentService.GetAllTreatmentsAsync();
            return Ok(treatments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var treatment = await _farmTreatmentService.GetTreatmentByIdAsync(id);
            if (treatment == null)
            {
                return NotFound(new { message = "Tratamiento no encontrado." });
            }
            return Ok(treatment);
        }

        [HttpGet("visit/{visitId}")]
        public async Task<IActionResult> GetByVisitId(Guid visitId)
        {
            var treatments = await _farmTreatmentService.GetTreatmentsByVisitIdAsync(visitId);
            return Ok(treatments);
        }

        [AllowAnonymous]
        [HttpGet("shared/{token}")]
        public async Task<IActionResult> GetSharedTreatment(Guid token)
        {
            try
            {
                var result = await _farmTreatmentService.GetTreatmentByShareTokenAsync(token);

                if (result == null)
                {
                    return NotFound(new { error = "El reporte de tratamiento no existe o el enlace no es válido." });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveFarmTreatment([FromBody] FarmTreatmentDto dto)
        {
            if (dto == null)
            {
                return BadRequest(new { error = "Los datos del tratamiento no son válidos." });
            }

            if (dto.VeterinarianId == Guid.Empty)
            {
                return BadRequest(new { error = "El identificador del veterinario no puede estar vacío." });
            }

            if (dto.FarmId == Guid.Empty)
            {
                return BadRequest(new { error = "El identificador de la explotación no puede estar vacío." });
            }

            try
            {
                var isSaved = await _farmTreatmentService.AddTreatmentAsync(dto);

                if (!isSaved)
                {
                    return StatusCode(500, new { error = "No se pudo guardar el tratamiento en la base de datos." });
                }

                return Ok(new { mensaje = "Tratamiento registrado correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error interno al guardar el tratamiento: {ex.Message}" });
            }
        }
    }
}