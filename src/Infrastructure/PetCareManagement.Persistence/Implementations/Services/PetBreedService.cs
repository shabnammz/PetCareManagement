using AutoMapper;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class PetBreedService : IPetBreedService
    {
        private readonly IPetBreedRepository _petBreedRepository;
        private readonly IPetSpeciesRepository _petSpeciesRepository;
        private readonly IMapper _mapper;

        public PetBreedService(IMapper mapper, IPetBreedRepository petBreedRepository, IPetSpeciesRepository petSpeciesRepository)
        {
            _mapper = mapper;
            _petBreedRepository = petBreedRepository;
            _petSpeciesRepository = petSpeciesRepository;
        }

        public async Task<GetPetBreedDto> CreateAsync(PostPetBreedDto dto)
        {
            bool speciesExists = await _petSpeciesRepository.AnyAsync(s => s.Id == dto.PetSpeciesId);
            if (!speciesExists)
                throw new NotFoundException("PetSpecies", dto.PetSpeciesId);

            bool breedExists = await _petBreedRepository
                .ExistsByNameAndSpeciesAsync( dto.Name,dto.PetSpeciesId);
            if (breedExists)
                throw new AlreadyExistsException($"Pet breed '{dto.Name}' already exists for this species.");

            var petBreed = _mapper.Map<PetBreed>(dto);
            petBreed.CreatedAt = DateTime.UtcNow;
            petBreed.IsDeleted = false;
            _petBreedRepository.Add(petBreed);
            await _petBreedRepository.SaveChangesAsync();

            var createdBreed = await _petBreedRepository.GetByIdWithSpeciesAsync(petBreed.Id);
            return _mapper.Map<GetPetBreedDto>(createdBreed);
        }

        public async Task DeleteAsync(long id)
        {
            var petBreed = await _petBreedRepository.GetByIdAsync(id, isIgnore: true);
            if (petBreed is null)
                throw new NotFoundException("PetBreed", id);

            bool isUsed = await _petBreedRepository.IsUsedByPetsAsync(id);
            if (isUsed)
                throw new ConflictException("Cannot delete pet breed. It is used by existing pets.");

            petBreed.IsDeleted = true;
            petBreed.UpdatedAt = DateTime.UtcNow;
            _petBreedRepository.Update(petBreed);
            await _petBreedRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<GetPetBreedListDto>> GetAllAsync()
        {
            var petBreeds = await _petBreedRepository.GetAllWithSpeciesAsync();
            return _mapper.Map<IEnumerable<GetPetBreedListDto>>(petBreeds);
        }

        public async Task<GetPetBreedDto?> GetByIdAsync(long id)
        {
            var petBreed = await _petBreedRepository.GetByIdWithSpeciesAsync(id);
            if (petBreed is null)
                throw new NotFoundException("PetBreed", id);
            return petBreed is null ? null : _mapper.Map<GetPetBreedDto>(petBreed);
        }

        public async Task<IEnumerable<GetPetBreedListDto>> GetBySpeciesIdAsync(long speciesId)
        {
            bool speciesExists = await _petSpeciesRepository.AnyAsync(s => s.Id == speciesId);
            if (!speciesExists)
                throw new NotFoundException("PetSpecies", speciesId);

            var petBreeds = await _petBreedRepository.GetBySpeciesIdAsync(speciesId);
            return _mapper.Map<IEnumerable<GetPetBreedListDto>>(petBreeds);
        }

        public async Task<GetPetBreedDto> UpdateAsync(long id, PutPetBreedDto dto)
        {
            var petBreed = await _petBreedRepository.GetByIdAsync(id);
            if (petBreed is null)
                throw new NotFoundException("PetBreed", id);

            long targetSpeciesId = dto.PetSpeciesId.HasValue ? dto.PetSpeciesId.Value : petBreed.PetSpeciesId;
            bool speciesExists = await _petSpeciesRepository.AnyAsync(s => s.Id == targetSpeciesId);
            if (!speciesExists)
                throw new NotFoundException("PetSpecies", targetSpeciesId);

            string targetName = dto.Name != null ? dto.Name : petBreed.Name;
            bool breedExists = await _petBreedRepository
                .ExistsByNameAndSpeciesAsync(targetName, targetSpeciesId, id);
            if (breedExists)
                throw new AlreadyExistsException(
                    $"Pet breed '{targetName}' already exists for this species.");

            _mapper.Map(dto, petBreed);
            petBreed.UpdatedAt = DateTime.UtcNow;
            _petBreedRepository.Update(petBreed);
            await _petBreedRepository.SaveChangesAsync();
            var updatedBreed = await _petBreedRepository.GetByIdWithSpeciesAsync(id);
            return _mapper.Map<GetPetBreedDto>(updatedBreed);
        }

    }
}
