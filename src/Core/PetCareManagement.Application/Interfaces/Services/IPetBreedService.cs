using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IPetBreedService
    {
        Task<IEnumerable<GetPetBreedListDto>> GetAllAsync();
        Task<IEnumerable<GetPetBreedListDto>> GetBySpeciesIdAsync(long speciesId);
        Task<GetPetBreedDto> GetByIdAsync(long id);
        Task<GetPetBreedDto> CreateAsync(PostPetBreedDto dto);
        Task<GetPetBreedDto> UpdateAsync(long id, PutPetBreedDto dto);
        Task DeleteAsync(long id);
    }
}
