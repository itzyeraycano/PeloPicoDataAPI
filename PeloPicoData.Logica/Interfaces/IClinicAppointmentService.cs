using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.DTOs;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IClinicAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetUpcomingAppointmentsByUserIdAsync(Guid userId);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByVeterinarianIdAsync(Guid vetId);
        Task<IEnumerable<AppointmentDto>> GetPendingAppointmentsAsync();
        Task<bool> RespondToAppointmentAsync(VetDecisionDto decision);
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, Guid currentUserId, string? role);
    }
}