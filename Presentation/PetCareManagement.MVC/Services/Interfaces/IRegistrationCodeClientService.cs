using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface IRegistrationCodeClientService
    {
        Task<List<RegistrationCodeListVM>> GetAllAsync(bool? isUsed = null, int page = 1, int take = 10);
        Task<RegistrationCodeListVM> GetByIdAsync(long id);
        Task CreateAsync(RegistrationCodeCreateVM vm);
        Task DeleteAsync(long id);
    }
}
