using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controladores
{
    [ApiController]
    [Route("[controller]")]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public MedicalRecordsController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MedicalRecordDto>>> GetAll()
        {
            var records = await _medicalRecordService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MedicalRecordDto>> GetById(Guid id)
        {
            var record = await _medicalRecordService.GetByIdAsync(id);
            if (record == null) return NotFound();
            return Ok(record);
        }

        [HttpGet("pet/{petId}")]
        public async Task<ActionResult<List<MedicalRecordDto>>> GetByPetId(Guid petId)
        {
            var records = await _medicalRecordService.GetByPetIdAsync(petId);
            return Ok(records);
        }

        [HttpGet("vet/{veterinarianId}")]
        public async Task<ActionResult<List<MedicalRecordDto>>> GetByVeterinarianId(Guid veterinarianId)
        {
            var records = await _medicalRecordService.GetByVeterinarianIdAsync(veterinarianId);
            return Ok(records);
        }

        [HttpGet("vaccines/{petId:guid}")]
        [Authorize(Roles = "Customer, Vet")]
        public async Task<IActionResult> GetVaccinesByPet(Guid petId)
        {
            var vaccines = await _medicalRecordService.GetVaccinesByPetIdAsync(petId);
            return Ok(vaccines);
        }

        [HttpPost]
        public async Task<ActionResult<MedicalRecordDto>> Create(MedicalRecordDto recordDto)
        {
            var createdRecord = await _medicalRecordService.CreateAsync(recordDto);
            return CreatedAtAction(nameof(GetById), new { id = createdRecord.Id }, createdRecord);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, MedicalRecordDto recordDto)
        {
            if (id != recordDto.Id) return BadRequest();
            await _medicalRecordService.UpdateAsync(recordDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _medicalRecordService.DeleteAsync(id);
            return NoContent();
        }


        [HttpPost("{petId}/treatment")]
        public async Task<IActionResult> CreateWithTreatment(Guid petId, [FromQuery] string diagnosis, [FromBody] ClinicTreatmentDto dto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (role != "Veterinarian")
            {
                return Forbid();
            }

            if (!Guid.TryParse(userIdStr, out var vetId))
            {
                return Unauthorized();
            }

            try
            {
                var result = await _medicalRecordService.CreateWithTreatmentAsync(dto, petId, diagnosis, vetId);
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "No se ha podido guardar el registro médico y el tratamiento." });
            }
        }

        [HttpPost("{petId}/vaccine")]
        public async Task<IActionResult> CreateWithVaccine(Guid petId, [FromQuery] string diagnosis, [FromBody] VaccineDto dto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (role != "Veterinarian")
            {
                return Forbid();
            }

            if (!Guid.TryParse(userIdStr, out var vetId))
            {
                return Unauthorized();
            }

            try
            {
                var result = await _medicalRecordService.CreateWithVaccineAsync(dto, petId, diagnosis, vetId);
                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(new { message = "No se ha podido registrar la vacuna." });
            }
        }
    }
}