using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class ClinicAppointmentService : IClinicAppointmentService
    {
        private readonly IClinicAppointmentRepository _appointmentRepository;
        private readonly IPetRepository _petRepository;

        public ClinicAppointmentService(IClinicAppointmentRepository appointmentRepository, IPetRepository petRepository)
        {
            _appointmentRepository = appointmentRepository;
            _petRepository = petRepository;
        }

        public async Task<IEnumerable<AppointmentDto>> GetUpcomingAppointmentsByUserIdAsync(Guid userId)
        {
            var appointments = await _appointmentRepository.GetAppointmentsByUserIdAsync(userId);

            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                DateTime = a.DateTime,
                Reason = a.Reason,
                Status = a.Status,
                Observations = a.Observations,
                PetName = a.Pet?.Name ?? string.Empty,
                VeterinarianId = a.VeterinarianId,
                VeterinarianName = a.Veterinarian?.Name ?? string.Empty
            }).ToList();
        }
        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByVeterinarianIdAsync(Guid vetId)
        {
            var appointments = await _appointmentRepository.GetByVeterinarianIdAsync(vetId);

            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                DateTime = a.DateTime,
                Reason = a.Reason,
                Status = a.Status,
                Observations = a.Observations,
                PetId = a.PetId,
                VeterinarianId = a.VeterinarianId,
                PetName = a.Pet != null ? a.Pet.Name : string.Empty
            });
        }
        public async Task<IEnumerable<AppointmentDto>> GetPendingAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetPendingAsync();

            return appointments.Select(a => new AppointmentDto
            {
                Id = a.Id,
                DateTime = a.DateTime,
                Reason = a.Reason,
                Status = a.Status,
                Observations = a.Observations,
                PetId = a.PetId,
                VeterinarianId = a.VeterinarianId,
                PetName = a.Pet != null ? a.Pet.Name : string.Empty
            });
        }
        public async Task<bool> RespondToAppointmentAsync(VetDecisionDto decision)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(decision.Id);

            if (appointment == null) return false;

            if (decision.IsAccepted)
            {
                appointment.Status = "Confirmada";
                appointment.VeterinarianId = decision.VeterinarianId;
                await _appointmentRepository.UpdateAsync(appointment);
            }
            else
            {
                await _appointmentRepository.DeleteAsync(appointment);
            }

            return true;
        }
        public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto, Guid currentUserId, string? role)
        {
            var pet = await _petRepository.GetByIdAsync(dto.PetId);

            if (pet == null)
            {
                throw new Exception("La mascota seleccionada no existe.");
            }

            if (role != "Vet" && pet.UserId != currentUserId)
            {
                throw new UnauthorizedAccessException("La mascota seleccionada no pertenece a tu cuenta.");
            }

            var appointment = new ClinicAppointment
            {
                Id = Guid.NewGuid(),
                PetId = dto.PetId,
                DateTime = dto.DateTime,
                Reason = dto.Reason,
                Observations = dto.Observations,
                Status = role == "Vet" ? "Confirmada" : "Pendiente",
                VeterinarianId = role == "Vet" ? currentUserId : null
            };

            var createdAppointment = await _appointmentRepository.AddAsync(appointment);

            return new AppointmentDto
            {
                Id = createdAppointment.Id,
                DateTime = createdAppointment.DateTime,
                Reason = createdAppointment.Reason,
                Status = createdAppointment.Status,
                Observations = createdAppointment.Observations,
                PetName = pet.Name
            };
        }

    }
}