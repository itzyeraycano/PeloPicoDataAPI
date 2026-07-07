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
    public class FarmsController : ControllerBase
    {
        private readonly IFarmService _farmService;

        public FarmsController(IFarmService farmService)
        {
            _farmService = farmService;
        }

        [HttpGet]
        public async Task<ActionResult<List<FarmDto>>> GetAll()
        {
            var farms = await _farmService.GetAllAsync();
            return Ok(farms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FarmDto>> GetById(Guid id)
        {
            var farm = await _farmService.GetByIdAsync(id);
            if (farm == null) return NotFound();
            return Ok(farm);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<List<FarmDto>>> GetByUserId(Guid userId)
        {
            var farms = await _farmService.GetByUserIdAsync(userId);
            return Ok(farms);
        }

        [HttpPost]
        public async Task<ActionResult<FarmDto>> Create(FarmDto farmDto)
        {
            var createdFarm = await _farmService.CreateAsync(farmDto);
            return CreatedAtAction(nameof(GetById), new { id = createdFarm.Id }, createdFarm);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, FarmDto farmDto)
        {
            if (id != farmDto.Id) return BadRequest();
            await _farmService.UpdateAsync(farmDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _farmService.DeleteAsync(id);
            return NoContent();
        }
    }
}