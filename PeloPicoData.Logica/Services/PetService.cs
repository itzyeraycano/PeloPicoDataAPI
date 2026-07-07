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
    public class PetService : IPetService
    {
        private readonly IPetRepository _petRepository;

        public PetService(IPetRepository petRepository)
        {
            _petRepository = petRepository;
        }

        public async Task<PetDto?> GetByIdAsync(Guid id)
        {
            var pet = await _petRepository.GetByIdAsync(id);
            if (pet == null) return null;

            return new PetDto
            {
                Id = pet.Id,
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                BirthDate = pet.BirthDate,
                UserId = pet.UserId,
                UserName = pet.User.Name
            };
        }

        public async Task<List<PetDto>> GetAllAsync()
        {
            var pets = await _petRepository.GetAllAsync();
            return pets.Select(p => new PetDto
            {
                Id = p.Id,
                Name = p.Name,
                Species = p.Species,
                Breed = p.Breed,
                BirthDate = p.BirthDate,
                UserId = p.UserId,
                UserName = p.User.Name
            }).ToList();
        }

        public async Task<List<PetDto>> GetByUserIdAsync(Guid userId)
        {
            var pets = await _petRepository.GetByUserIdAsync(userId);

            return pets.Select(p => new PetDto
            {
                Id = p.Id,
                Name = p.Name,
                Species = p.Species,
                Breed = p.Breed,
                BirthDate = p.BirthDate,
                UserId = p.UserId,
                UserName = p.User != null ? p.User.Name : string.Empty
            }).ToList();
        }

        public async Task<PetDto> CreateAsync(PetDto petDto)
        {
            var pet = new Pet
            {
                Id = Guid.NewGuid(),
                Name = petDto.Name,
                Species = petDto.Species,
                Breed = petDto.Breed,
                BirthDate = petDto.BirthDate,
                UserId = petDto.UserId
            };

            await _petRepository.AddAsync(pet);
            petDto.Id = pet.Id;
            return petDto;
        }

        public async Task UpdateAsync(PetDto petDto)
        {
            var pet = new Pet
            {
                Id = petDto.Id,
                Name = petDto.Name,
                Species = petDto.Species,
                Breed = petDto.Breed,
                BirthDate = petDto.BirthDate,
                UserId = petDto.UserId
            };

            await _petRepository.UpdateAsync(pet);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _petRepository.DeleteAsync(id);
        }
    }
}