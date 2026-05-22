using PetCareManagement.Application.DTOs.AdoptionRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Services
{
    public interface IAdoptionRequestService
    {
        Task<IQueryable<GetAdoptionRequestItemDto>> GetAllAsync();
        //Task<GetAdoptionRequestDto> GetByIdAsync(long id);
        Task CreateAsync(PostAdoptionRequestDto dto, long customerId);
        Task UpdateStatusAsync(long id, UpdateAdoptionStatusDto dto);
        Task CancelAsync(long id, long customerId);
        Task DeleteAsync(long id);
        Task<GetAdoptionRequestDto> GetByIdAsync(long id, long customerId, bool isAdmin);
    }
}
