using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistencia.Interfaces
{
    public interface IPetRepository
    {
        Task<Pet> GetByIdAsync(Guid id);
        Task<List<Pet>> GetAllAsync();
        Task<List<Pet>> GetByUserIdAsync(Guid userId);
        Task AddAsync(Pet pet);
        Task UpdateAsync(Pet pet);
        Task DeleteAsync(Guid id);
    }
}