using PeloPicoData.Core.DTOs;
using PeloPicoData.Core.Entities;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistence.Interfaces;
using PeloPicoData.Persistencia.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Services
{
    public class FarmVisitService : IFarmVisitService
    {
        private readonly IFarmVisitRepository _visitRepository;
        private readonly IFarmRepository _farmRepository;

        public FarmVisitService(IFarmVisitRepository visitRepository, IFarmRepository farmRepository)
        {
            _visitRepository = visitRepository;
            _farmRepository = farmRepository;
        }

        public async Task<IEnumerable<FarmVisitDto>> GetVisitsByFarmIdAsync(Guid farmId)
        {
            var visits = await _visitRepository.GetByFarmIdAsync(farmId);

            return visits.Select(v => new FarmVisitDto
            {
                Id = v.Id,
                VisitDate = v.VisitDate,
                Reason = v.Reason ?? string.Empty,
                Status = v.Status ?? string.Empty,
                FarmId = v.FarmId,
                VeterinarianId = v.VeterinarianId,
                VeterinarianName = v.Veterinarian?.Name ?? string.Empty
            }).ToList();
        }
        public async Task<IEnumerable<FarmVisitDto>> GetVisitsByVeterinarianIdAsync(Guid vetId)
        {
            var visits = await _visitRepository.GetByVeterinarianIdAsync(vetId);

            return visits.Select(v => new FarmVisitDto
            {
                Id = v.Id,
                VisitDate = v.VisitDate,
                Reason = v.Reason,
                Status = v.Status,
                FarmId = v.FarmId,
                VeterinarianId = v.VeterinarianId,
                FarmName = v.Farm != null ? v.Farm.Name : string.Empty
            });
        }
        public async Task<IEnumerable<FarmVisitDto>> GetPendingVisitsAsync()
        {
            var visits = await _visitRepository.GetPendingAsync();

            return visits.Select(v => new FarmVisitDto
            {
                Id = v.Id,
                VisitDate = v.VisitDate,
                Reason = v.Reason,
                Status = v.Status,
                FarmId = v.FarmId,
                VeterinarianId = v.VeterinarianId,
                FarmName = v.Farm != null ? v.Farm.Name : string.Empty
            });
        }
        public async Task<bool> RespondToVisitAsync(VetDecisionDto decision)
        {
            var visit = await _visitRepository.GetByIdAsync(decision.Id);

            if (visit == null) return false;

            if (decision.IsAccepted)
            {
                visit.Status = "Confirmada";
                visit.VeterinarianId = decision.VeterinarianId;
                await _visitRepository.UpdateAsync(visit);
            }
            else
            {
                await _visitRepository.DeleteAsync(visit);
            }

            return true;
        }
        public async Task<FarmVisitDto> CreateVisitAsync(CreateVisitDto dto, Guid currentUserId, string? role)
        {
            var farm = await _farmRepository.GetByIdAsync(dto.FarmId);

            if (farm == null)
            {
                throw new Exception("La explotación seleccionada no existe.");
            }

            if (role != "Vet" && farm.UserId != currentUserId)
            {
                throw new UnauthorizedAccessException("La explotación seleccionada no pertenece a tu cuenta.");
            }

            var visit = new FarmVisit
            {
                Id = Guid.NewGuid(),
                FarmId = dto.FarmId,
                VisitDate = dto.VisitDate,
                Reason = dto.Reason,
                Status = role == "Vet" ? "Confirmada" : "Pendiente",
                VeterinarianId = role == "Vet" ? currentUserId : null
            };

            var createdVisit = await _visitRepository.AddAsync(visit);

            return new FarmVisitDto
            {
                Id = createdVisit.Id,
                VisitDate = createdVisit.VisitDate,
                Reason = createdVisit.Reason,
                Status = createdVisit.Status,
                FarmId = createdVisit.FarmId,
                FarmName = farm.Name,
                VeterinarianId = createdVisit.VeterinarianId
            };
        }

    }
}