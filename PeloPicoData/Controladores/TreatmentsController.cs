using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Logic.Interfaces;
using System;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controladores
{
    [Route("[controller]")]
    [ApiController]
    public class TreatmentsController : ControllerBase
    {
        private readonly IMedicalRecordService _medicalRecordService;

        public TreatmentsController(IMedicalRecordService medicalRecordService)
        {
            _medicalRecordService = medicalRecordService;
        }

        [HttpGet("{petId:guid}")]
        [Authorize(Roles = "Customer, Vet")]
        public async Task<IActionResult> GetTreatmentsByPet(Guid petId)
        {
            var treatments = await _medicalRecordService.GetTreatmentsByPetIdAsync(petId);
            return Ok(treatments);
        }
    }
}