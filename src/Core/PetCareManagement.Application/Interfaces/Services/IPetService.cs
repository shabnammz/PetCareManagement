using PetCareManagement.Application.DTOs;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IPetService
    {
        Task<GetPetDetailsDto> GetByIdAsync(long id);
        Task<IEnumerable<GetPetItemDto>> GetAllAsync();
        Task<IEnumerable<GetPetItemDto>> GetAllArchivedAsync();
        Task<IEnumerable<GetPetItemDto>> GetAvailablePetsAsync();
        Task<IEnumerable<GetPetItemDto>> GetPetsBySpeciesAsync(long speciesId);
        Task<IEnumerable<GetPetItemDto>> GetPetsByBreedAsync(long breedId);
        Task<IEnumerable<GetPetItemDto>> GetPetsByStatusAsync(PetStatus status);
        Task<GetPetDetailsDto> CreateAsync(PostPetDto dto);
        Task<GetPetDetailsDto> UpdateAsync(long id, PutPetDto dto);
        Task<bool> DeleteAsync(long id);
        Task<bool> SoftDeleteAsync(long id);
        Task<bool> RestoreAsync(long id);
    }
}
