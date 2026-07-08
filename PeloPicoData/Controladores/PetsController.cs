using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeloPicoData.Core.DTOs;
using PeloPicoData.Logic.Interfaces;
using PeloPicoData.Persistencia.Context;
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
        private readonly ApplicationDbContext _context;

        public PetsController(IPetService petService,ApplicationDbContext context)
        {
            _petService = petService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PetDto>>> GetAll()
        {
            var pets = await _context.Pets
        .Include(p => p.User) // Incluimos al dueño
        .Select(p => new
        {
            // Seleccionamos a mano solo lo que queremos que vea Swagger
            Id = p.Id,
            Name = p.Name,
            Species = p.Species,
            Breed = p.Breed,
            BirthDate = p.BirthDate,
            OwnerId = p.UserId,
            OwnerName = p.User.Name // Sacamos el nombre del dueño sin traernos todo el objeto User
        })
        .ToListAsync();

            // CHIVATO: Esto imprimirá en los logs de Docker cuántas mascotas encontró realmente en memoria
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