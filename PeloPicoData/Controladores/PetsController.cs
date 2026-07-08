using Microsoft.AspNetCore.Mvc;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PeloPicoData.API.Controladores
{
    [ApiController]
    [Route("[controller]")]
    public class PetsController : ControllerBase
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        [HttpGet]
        public async Task<ActionResult<List<PetDto>>> GetAll()
        {
            var pets = await _petService.GetAllAsync();
            Console.WriteLine($"\n---> MASCOTAS ENCONTRADAS POR C#: {pets.Count} <--- \n");
            return Ok(pets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PetDto>> GetById(Guid id)
        {
            var pet = await _petService.GetByIdAsync(id);
            if (pet == null) return NotFound();
            return Ok(pet);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<PetDto>>> GetByUserId(Guid userId)
        {
            var pets = await _petService.GetByUserIdAsync(userId);
            return Ok(pets);
        }

        [HttpPost]
        public async Task<ActionResult<PetDto>> Create(PetDto petDto)
        {
            var createdPet = await _petService.CreateAsync(petDto);
            return CreatedAtAction(nameof(GetById), new { id = createdPet.Id }, createdPet);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, PetDto petDto)
        {
            if (id != petDto.Id) return BadRequest();
            await _petService.UpdateAsync(petDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _petService.DeleteAsync(id);
            return NoContent();
        }
    }
}