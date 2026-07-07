using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.Entities;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IClinicAppointmentRepository
    {

        Task<IEnumerable<ClinicAppointment>> GetAppointmentsByUserIdAsync(Guid userId);
        Task<IEnumerable<ClinicAppointment>> GetByVeterinarianIdAsync(Guid vetId);
        Task<IEnumerable<ClinicAppointment>> GetPendingAsync();
        Task<ClinicAppointment?> GetByIdAsync(Guid id);
        Task UpdateAsync(ClinicAppointment appointment);
        Task<ClinicAppointment> AddAsync(ClinicAppointment appointment);
        Task DeleteAsync(ClinicAppointment appointment);
    }
}