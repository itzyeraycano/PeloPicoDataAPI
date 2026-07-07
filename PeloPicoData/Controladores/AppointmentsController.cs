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
    public class AppointmentsController : ControllerBase
    {
        private readonly IClinicAppointmentService _appointmentService;

        public AppointmentsController(IClinicAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetUpcomingAppointments()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdStr, out var userId)) return Unauthorized();

            var appointments = await _appointmentService.GetUpcomingAppointmentsByUserIdAsync(userId);
            return Ok(appointments);
        }

        [HttpPost]
        [Authorize(Roles = "Customer,Vet")]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (!Guid.TryParse(userIdStr, out var currentUserId)) return Unauthorized();

            var appointment = await _appointmentService.CreateAppointmentAsync(dto, currentUserId, role);
            return Ok(appointment);
        }


    }
}