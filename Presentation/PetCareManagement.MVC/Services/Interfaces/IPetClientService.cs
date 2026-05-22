using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface IPetClientService
    {
        Task<List<PetListVM>> GetAllAsync();
        Task<List<PetListVM>> GetAllArchivedAsync();
        Task<PetDetailsVM> GetByIdAsync(long id);
        Task CreateAsync(PetCreateVM vm);
        Task UpdateAsync(PetEditVM vm);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
        Task DeleteAsync(long id);
    }
}
