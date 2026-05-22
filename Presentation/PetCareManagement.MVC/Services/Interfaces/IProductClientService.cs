using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface IProductClientService
    {
        Task<List<ProductListVM>> GetAllAsync(int page = 1, int take = 10);
        Task<List<ProductListVM>> GetAllArchivedAsync(int page = 1, int take = 10);
        Task<ProductDetailsVM> GetByIdAsync(long id);
        Task CreateAsync(CreateProductVM vm);
        Task UpdateAsync(EditProductVM vm);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
        Task DeleteAsync(long id);
    }
}
