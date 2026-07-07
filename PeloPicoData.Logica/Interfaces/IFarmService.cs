using PeloPicoData.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IFarmService
    {
        Task<FarmDto?> GetByIdAsync(Guid id);
        Task<List<FarmDto>> GetAllAsync();
        Task<List<FarmDto>> GetByUserIdAsync(Guid userId);
        Task<FarmDto> CreateAsync(FarmDto farmDto);
        Task UpdateAsync(FarmDto farmDto);
        Task DeleteAsync(Guid id);
    }
}