using PetCareManagement.MVC.ViewModels;

namespace PetCareManagement.MVC.Services.Interfaces
{
    public interface ITimeSlotClientService
    {
        Task<List<TimeSlotListVM>> GetAllAsync(int page = 1, int take = 10);
        Task<List<TimeSlotListVM>> GetAllArchivedAsync(int page = 1, int take = 10);
        Task<TimeSlotListVM> GetByIdAsync(long id);
        Task CreateAsync(TimeSlotCreateVM vm);
        Task UpdateAsync(TimeSlotEditVM vm);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
        Task DeleteAsync(long id);
    }
}
