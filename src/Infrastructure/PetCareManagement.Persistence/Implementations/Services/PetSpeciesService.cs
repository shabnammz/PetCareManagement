using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;
using PetCareManagement.Persistence.Implementations.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class PetSpeciesService : IPetSpeciesService
    {
        private readonly IPetSpeciesRepository _repository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;

        public PetSpeciesService(
            IPetSpeciesRepository repository, 
            IMapper mapper, 
            IFileStorageService fileStorageService)
        {
            _repository = repository;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
        }

        public async Task<IEnumerable<GetPetSpeciesItemDto>> GetAllAsync(int page, int take)
        {
            var species = await _repository.GetAll(
                sort: null,
                filter: null,
                isDescending: false,
                isIgnore: false,
                asNoTracking: false,
                page: page,
                take: take).ToListAsync();
            return _mapper.Map<IEnumerable<GetPetSpeciesItemDto>>(species);
        }

        public async Task<GetPetSpeciesDetailDto?> GetByIdAsync(long id)
        {
            var species = await _repository.GetByIdAsync(id,false);
            if (species is null)
                throw new NotFoundException($"Pet species with id {id} not found.");

            return _mapper.Map<GetPetSpeciesDetailDto>(species);
        }

        public async Task<GetPetSpeciesItemDto> CreateAsync(PostPetSpeciesDto dto)
        {
            string normalizedName = dto.Name.ToLower().Trim();
            if (await _repository.ExistsByNameAsync(normalizedName))
                throw new AlreadyExistsException($"Pet species with '{normalizedName}' name already exists.");

            var species = _mapper.Map<PetSpecies>(dto);
            species.Name = normalizedName;

            if (dto.PetIcon == null)
                throw new Domain.Exceptions.InvalidOperationException("Image is null");

            species.PetIcon = await _fileStorageService.FileCreateAsync(dto.PetIcon);
            species.CreatedAt = DateTime.UtcNow;
            species.CreatedBy = "Admin";
            _repository.Add(species);
            await _repository.SaveChangesAsync();
            return _mapper.Map<GetPetSpeciesItemDto>(species);
        }

        public async Task<GetPetSpeciesItemDto> UpdateAsync(long id, PutPetSpeciesDto dto)
        {
            var existingSpecies = await _repository.GetByIdAsync(id);
            if (existingSpecies is null)
                throw new NotFoundException($"Pet species with id {id} not found.");

            string normalizedName = dto.Name.ToLower().Trim();
            if (await _repository.ExistsByNameAsync(normalizedName, id))
                throw new AlreadyExistsException($"Another pet species with '{normalizedName}' name already exists.");

            _mapper.Map(dto, existingSpecies);
            existingSpecies.Name = normalizedName;

            if (dto.NewPetIcon is not null)
            {
                await _fileStorageService.FileDeleteAsync(existingSpecies.PetIcon);
                existingSpecies.PetIcon = await _fileStorageService.FileCreateAsync(dto.NewPetIcon);
            }

            existingSpecies.UpdatedAt = DateTime.UtcNow;
            _repository.Update(existingSpecies);
            await _repository.SaveChangesAsync();
            return _mapper.Map<GetPetSpeciesItemDto>(existingSpecies);
        }

        public async Task DeleteAsync(long id)
        {
            var species = await _repository.GetByIdAsync(id);

            if (species is null)
                throw new NotFoundException($"Pet species with id {id} not found.");

            species.IsDeleted = true;
            _repository.Update(species);
            await _repository.SaveChangesAsync();
    
        }

        public async Task<bool> ExistsAsync(long id)
        {
            return await _repository.AnyAsync(ps => ps.Id == id && !ps.IsDeleted);
        }

        public async Task<IEnumerable<GetPetSpeciesItemDto>> SearchAsync(string search, int page, int take) 
        {
            if (string.IsNullOrWhiteSpace(search))
                return await GetAllAsync(page, take);

            var species = await _repository.SearchByNameAsync(search,  page, take);
            return _mapper.Map<IEnumerable<GetPetSpeciesItemDto>>(species);
        }

        public async Task RestoreAsync(long id)
        {
            var petSpecies = await _repository.GetByIdAsync(id, isIgnore: true);
            if (petSpecies is null)
                throw new NotFoundException($"Pet species with id {id} not found.");
            if (!petSpecies.IsDeleted)
                throw new BadRequestException($"Pet species with id {id} is not archived.");

            petSpecies.IsDeleted = false;
            _repository.Update(petSpecies);
            await _repository.SaveChangesAsync();
        }

        public async Task<IEnumerable<GetPetSpeciesItemDto>> GetAllArchivedAsync(int page, int take)
        {
            var petSpecies = await _repository.GetAll(
                sort: null,
                filter: ts => ts.IsDeleted,
                isDescending: false,
                isIgnore: true,
                asNoTracking: false,
                page: page,
                take: take).ToListAsync();
            return _mapper.Map<IEnumerable<GetPetSpeciesItemDto>>(petSpecies);
        }
    }
}
