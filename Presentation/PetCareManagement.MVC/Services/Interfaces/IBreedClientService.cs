using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface IBreedClientService
    {
        Task<List<BreedListVM>> GetAllAsync();
        Task<BreedDetailsVM> GetByIdAsync(long id);
        Task CreateAsync(BreedCreateVM vm);
        Task UpdateAsync(BreedEditVM vm);
        Task DeleteAsync(long id);
    }
}
