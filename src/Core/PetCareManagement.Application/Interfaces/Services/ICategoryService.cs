using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<GetCategoryItemDto>> GetAllAsync(int page, int take);
        Task<IReadOnlyList<GetCategoryItemDto>> GetAllArchivedAsync(int page, int take);
        Task<GetCategoryDetailsDto> GetByIdAsync(long id);
        Task CreateAsync(PostCategoryDto categoryDto);
        Task UpdateAsync(long id, PutCategoryDto categoryDto);
        Task DeleteAsync(long id);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);

    }
}
