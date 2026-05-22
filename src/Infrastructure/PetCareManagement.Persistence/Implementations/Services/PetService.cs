using AutoMapper;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class PetService : IPetService
    {

        private readonly IPetRepository _petRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;

        public PetService(IFileStorageService fileStorageService, IPetRepository petRepository, IMapper mapper)
        {
            _fileStorageService = fileStorageService;
            _petRepository = petRepository;
            _mapper = mapper;
        }

        public async Task<GetPetDetailsDto> CreateAsync(PostPetDto dto)
        {
            if (await _petRepository.ExistsByNameAsync(dto.Name))
                throw new AlreadyExistsException($"Pet with name '{dto.Name}' already exists.");

            var pet = _mapper.Map<Pet>(dto);
            pet.CreatedAt = DateTime.UtcNow;

            if (dto.Image == null)
                throw new Domain.Exceptions.InvalidOperationException("Image is null");

            pet.Image = await _fileStorageService.FileCreateAsync(dto.Image);

            _petRepository.Add(pet);
            await _petRepository.SaveChangesAsync();
            var created = await _petRepository.GetByIdWithDetailsAsync(pet.Id);
            return _mapper.Map<GetPetDetailsDto>(created);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var pet = await _petRepository.GetByIdAsync(id, isIgnore: true);
            if (pet is null)
                throw new NotFoundException($"Pet with id {id} not found.");

            if (pet.Image is not null)
                await _fileStorageService.FileDeleteAsync(pet.Image);
            _petRepository.Delete(pet);
            await _petRepository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<GetPetItemDto>> GetAllArchivedAsync()
        {
            var pets = await _petRepository.GetAllArchivedWithDetailsAsync();
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<IEnumerable<GetPetItemDto>> GetAllAsync()
        {
            var pets = await _petRepository.GetAllWithDetailsAsync();
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<IEnumerable<GetPetItemDto>> GetAvailablePetsAsync()
        {
            var pets = await _petRepository.GetAvailablePetsAsync();
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<GetPetDetailsDto> GetByIdAsync(long id)
        {
            var pet = await _petRepository.GetByIdWithDetailsAsync(id);
            if (pet is null)
                throw new NotFoundException($"Pet with id {id} not found.");

            return _mapper.Map<GetPetDetailsDto>(pet);
        }

        public async Task<IEnumerable<GetPetItemDto>> GetPetsByBreedAsync(long breedId)
        {
            var pets = await _petRepository.GetPetsByBreedAsync(breedId);
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<IEnumerable<GetPetItemDto>> GetPetsBySpeciesAsync(long speciesId)
        {
            var pets = await _petRepository.GetPetsBySpeciesAsync(speciesId);
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<IEnumerable<GetPetItemDto>> GetPetsByStatusAsync(PetStatus status)
        {
            var pets = await _petRepository.GetPetsByStatusAsync(status);
            return _mapper.Map<IEnumerable<GetPetItemDto>>(pets);
        }

        public async Task<bool> RestoreAsync(long id)
        {
            var pet = await _petRepository.GetByIdAsync(id, isIgnore: true);
            if (pet is null)
                throw new NotFoundException($"Pet with id {id} not found.");

            if (!pet.IsDeleted)
                throw new BadRequestException($"Pet with id {id} is not deleted.");

            pet.IsDeleted = false;
            _petRepository.Update(pet);
            await _petRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteAsync(long id)
        {
            var pet = await _petRepository.GetByIdAsync(id);
            if (pet is null)
                throw new NotFoundException($"Pet with id {id} not found.");

            pet.IsDeleted = true;
            _petRepository.Update(pet);
            await _petRepository.SaveChangesAsync();
            return true;
        }

        public async Task<GetPetDetailsDto> UpdateAsync(long id, PutPetDto dto)
        {
            var pet = await _petRepository.GetByIdWithDetailsAsync(id);
            if (pet is null)
                throw new NotFoundException($"Pet with id {id} not found.");

            if (await _petRepository.ExistsByNameAsync(dto.Name, excludeId: id))
                throw new AlreadyExistsException($"Pet with name '{dto.Name}' already exists.");

            if (dto.Image is not null)
            {
                if (pet.Image is not null)
                    await _fileStorageService.FileDeleteAsync(pet.Image);

                pet.Image = await _fileStorageService.FileCreateAsync(dto.Image);
            }

            _mapper.Map(dto, pet);
            _petRepository.Update(pet);
            await _petRepository.SaveChangesAsync();
            var updated = await _petRepository.GetByIdWithDetailsAsync(pet.Id);
            if (updated is null)
                throw new NotFoundException("Pet not found after update.");
            return _mapper.Map<GetPetDetailsDto>(updated);
        }
    }
}
