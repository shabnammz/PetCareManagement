using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IPetSpeciesService
    {
        Task<IEnumerable<GetPetSpeciesItemDto>> GetAllAsync(int page, int take);
        Task<IEnumerable<GetPetSpeciesItemDto>> GetAllArchivedAsync(int page, int take);
        Task<GetPetSpeciesDetailDto?> GetByIdAsync(long id);
        Task<IEnumerable<GetPetSpeciesItemDto>> SearchAsync(string search, int page, int take);
        Task<GetPetSpeciesItemDto> CreateAsync(PostPetSpeciesDto dto);
        Task<GetPetSpeciesItemDto> UpdateAsync(long id, PutPetSpeciesDto dto);
        Task DeleteAsync(long id);
        Task<bool> ExistsAsync(long id);
        Task RestoreAsync(long id);
    }
}
