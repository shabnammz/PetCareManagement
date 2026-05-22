using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface ISpeciesClientService
    {
        Task<List<SpeciesListVM>> GetAllAsync(int page = 1, int take = 10);
        Task<List<SpeciesListVM>> GetAllArchivedAsync(int page = 1, int take = 10);
        Task<SpeciesDetailsVM> GetByIdAsync(long id);
        Task CreateAsync(SpeciesCreateVM vm);
        Task UpdateAsync(SpeciesEditVM vm);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
    }
}
