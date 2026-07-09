using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Logic.Services;
using System;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controladores
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IPetService _petService;

        public UsersController(IUserService userService, IPetService petService)
        {
            _userService = userService;
            _petService = petService;
        }

        [HttpGet]
        [Authorize(Roles = "Vet")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = "Vet,Customer,Rancher")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound("Usuario no encontrado.");
            return Ok(user);
        }

        [HttpGet("pets/{userId:guid}")]
        [Authorize(Roles = "Vet,Customer")]
        public async Task<IActionResult> GetUserPets(Guid userId)
        {
            var pets = await _petService.GetByUserIdAsync(userId);
            return Ok(pets);
        }

        [HttpGet("{name}")]
        [Authorize(Roles = "Vet")]
        public async Task<IActionResult> GetUserByName(string name)
        {
            var user = await _userService.GetUserByNameAsync(name);
            if (user == null) return NotFound("Usuario no encontrado.");
            return Ok(user);
        }

        [HttpGet("pet/{petId}")]
        [Authorize(Roles = "Vet,Customer")]
        public async Task<IActionResult> GetUserByPetId(Guid petId)
        {
            try
            {
                var user = await _userService.GetByPetIdAsync(petId);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("farm/{farmId}")]
        [Authorize(Roles = "Vet,Rancher")]
        public async Task<IActionResult> GetUserByFarmId(Guid farmId)
        {
            try
            {
                var user = await _userService.GetByFarmIdAsync(farmId);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Vet")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            await _userService.DeleteUserAsync(id);
            return Ok("Usuario eliminado correctamente.");
        }
    }
}