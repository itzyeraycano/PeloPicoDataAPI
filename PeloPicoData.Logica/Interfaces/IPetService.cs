using PeloPicoData.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IPetService
    {
        Task<PetDto?> GetByIdAsync(Guid id);
        Task<List<PetDto>> GetAllAsync();
        Task<List<PetDto>> GetByUserIdAsync(Guid userId);
        Task<PetDto> CreateAsync(PetDto petDto);
        Task UpdateAsync(PetDto petDto);
        Task DeleteAsync(Guid id);
    }
}