using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface ITimeSlotService
    {
        Task<IEnumerable<GetTimeSlotItemDto>> GetAllActiveAsync(int page, int take);
        Task<IEnumerable<GetTimeSlotItemDto>> GetAllArchivedAsync(int page, int take);
        Task<GetTimeSlotItemDto?> GetByIdAsync(long id);
        Task<GetTimeSlotItemDto> CreateAsync(PostTimeSlotDto dto);
        Task UpdateAsync(long id, PutTimeSlotDto dto);
        Task DeleteAsync(long id);
        Task SoftDeleteAsync(long id);
        Task RestoreAsync(long id);
    }
}
