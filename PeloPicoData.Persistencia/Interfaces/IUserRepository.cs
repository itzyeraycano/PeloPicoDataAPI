using PeloPicoData.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.Persistence.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<User?> GetByEmailAsync(string email);
        Task<string?> GetUserRoleAsync(Guid id);
        Task<User> GetByNameAsync(string name);
        Task<string?> GetUserNameAsync(Guid id);
        Task<User?> GetByPetIdAsync(Guid petId);
        Task<User?> GetByFarmIdAsync(Guid petId);
        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
        Task<bool> ExistsByEmailAsync(string email);
        Task DeleteAsync(User user);


    }
}