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
    public class FarmService : IFarmService
    {
        private readonly IFarmRepository _farmRepository;

        public FarmService(IFarmRepository farmRepository)
        {
            _farmRepository = farmRepository;
        }

        public async Task<FarmDto?> GetByIdAsync(Guid id)
        {
            var farm = await _farmRepository.GetByIdAsync(id);
            if (farm == null) return null;

            return new FarmDto
            {
                Id = farm.Id,
                RegaCode = farm.RegaCode,
                Name = farm.Name,
                Species = farm.Species,
                UserId = farm.UserId,
                UserName = farm.User.Name,
            };
        }

        public async Task<List<FarmDto>> GetAllAsync()
        {
            var farms = await _farmRepository.GetAllAsync();
            return farms.Select(f => new FarmDto
            {
                Id = f.Id,
                RegaCode = f.RegaCode,
                Name = f.Name,
                Species = f.Species,
                UserId = f.UserId,
                UserName = f.User.Name,
            }).ToList();
        }

        public async Task<List<FarmDto>> GetByUserIdAsync(Guid userId)
        {
            var farms = await _farmRepository.GetByUserIdAsync(userId);
            return farms.Select(f => new FarmDto
            {
                Id = f.Id,
                RegaCode = f.RegaCode,
                Name = f.Name,
                Species = f.Species,
                UserId = f.UserId,
                UserName = f.User.Name,
            }).ToList();
        }

        public async Task<FarmDto> CreateAsync(FarmDto farmDto)
        {
            var farm = new Farm
            {
                Id = Guid.NewGuid(),
                RegaCode = farmDto.RegaCode,
                Name = farmDto.Name,
                Species = farmDto.Species,
                UserId = farmDto.UserId,
            };

            await _farmRepository.AddAsync(farm);
            farmDto.Id = farm.Id;
            return farmDto;
        }

        public async Task UpdateAsync(FarmDto farmDto)
        {
            var farm = new Farm
            {
                Id = farmDto.Id,
                RegaCode = farmDto.RegaCode,
                Name = farmDto.Name,
                Species = farmDto.Species,
                UserId = farmDto.UserId,
            };

            await _farmRepository.UpdateAsync(farm);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _farmRepository.DeleteAsync(id);
        }
    }
}