using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IAppointmentService
    {
        Task<List<GetAppointmentItemDto>> GetAllAsync();
        Task<GetAppointmentDto> GetByIdAsync(long id);
        Task CreateAsync(PostAppointmentDto dto, string appUserId);
        Task UpdateAsync(PutAppointmentDto dto);
        Task CancelAsync(long id, string appUserId, string? cancellationReason);
        Task MarkAsNoShowAsync(long id, string appUserId);
        Task DeleteAsync(long id);
    }
}
