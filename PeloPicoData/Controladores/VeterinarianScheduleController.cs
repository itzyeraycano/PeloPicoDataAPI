using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Logic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class VeterinarianScheduleController : ControllerBase
    {
        private readonly IClinicAppointmentService _clinicService;
        private readonly IFarmVisitService _farmService;

        public VeterinarianScheduleController(IClinicAppointmentService clinicService, IFarmVisitService farmService)
        {
            _clinicService = clinicService;
            _farmService = farmService;
        }

        [HttpGet("{vetId}")]
        public async Task<IActionResult> GetVetSchedule(Guid vetId)
        {
            var clinicAppointments = await _clinicService.GetAppointmentsByVeterinarianIdAsync(vetId);

            var farmVisits = await _farmService.GetVisitsByVeterinarianIdAsync(vetId);

            var schedule = new List<VetScheduleItemDto>();

            schedule.AddRange(clinicAppointments.Select(a => new VetScheduleItemDto
            {
                Id = a.Id,
                Type = "CLÍNICA",
                TargetName = a.PetName,
                Date = a.DateTime,
                Reason = a.Reason ?? string.Empty,
                Status = a.Status ?? string.Empty
            }));

            schedule.AddRange(farmVisits.Select(v => new VetScheduleItemDto
            {
                Id = v.Id,
                Type = "GANADERÍA",
                TargetName = v.FarmName,
                Date = v.VisitDate,
                Reason = v.Reason ?? string.Empty,
                Status = v.Status ?? string.Empty
            }));

            var sortedSchedule = schedule.OrderBy(s => s.Date).ToList();

            return Ok(sortedSchedule);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var pendingClinics = await _clinicService.GetPendingAppointmentsAsync();
            var pendingFarms = await _farmService.GetPendingVisitsAsync();

            var schedule = new List<VetScheduleItemDto>();

            schedule.AddRange(pendingClinics.Select(a => new VetScheduleItemDto
            {
                Id = a.Id,
                Type = "CLÍNICA",
                TargetName = a.PetName,
                Date = a.DateTime,
                Reason = a.Reason ?? string.Empty,
                Status = a.Status ?? string.Empty
            }));

            schedule.AddRange(pendingFarms.Select(v => new VetScheduleItemDto
            {
                Id = v.Id,
                Type = "GANADERÍA",
                TargetName = v.FarmName,
                Date = v.VisitDate,
                Reason = v.Reason ?? string.Empty,
                Status = v.Status ?? string.Empty
            }));

            var sortedSchedule = schedule.OrderBy(s => s.Date).ToList();

            return Ok(sortedSchedule);
        }

        [HttpPost("decision")]
        public async Task<IActionResult> MakeDecision([FromBody] VetDecisionDto decision)
        {
            bool result = false;

            if (decision.Type.ToUpper() == "CLÍNICA")
            {
                result = await _clinicService.RespondToAppointmentAsync(decision);
            }
            else if (decision.Type.ToUpper() == "GANADERÍA")
            {
                result = await _farmService.RespondToVisitAsync(decision);
            }
            else
            {
                return BadRequest(new { message = "Tipo de evento no válido." });
            }

            if (!result)
            {
                return NotFound(new { message = "No se ha encontrado la cita o visita." });
            }

            string responseMessage = decision.IsAccepted ? "La cita ha sido confirmada con éxito." : "La cita ha sido rechazada y eliminada.";

            return Ok(new { message = responseMessage });
        }
    }
}