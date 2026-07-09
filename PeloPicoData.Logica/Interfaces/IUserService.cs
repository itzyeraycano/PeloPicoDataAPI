using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PeloPicoData.Core.DTOs;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<UserDto> GetUserByNameAsync(string name);
        Task<UserDto> GetByPetIdAsync(Guid petId);
        Task<UserDto> GetByFarmIdAsync(Guid petId);
        Task DeleteUserAsync(Guid id);
    }
}