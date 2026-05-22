using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<IReadOnlyList<GetProductListDto>> GetAllAsync(int page, int take);
        Task<IReadOnlyList<GetProductListDto>> GetAllArchivedAsync(int page, int take);
        Task<GetProductDetailsDto> GetByIdAsync(long id);
        Task CreateProductAsync(PostProductDto productDto);
        Task UpdateProductAsync(long id, PutProductDto productDto);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
        Task HardDeleteAsync(long id);
    }

}
