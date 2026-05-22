using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface IServiceProviderRepository
    {
        Task<ServiceProvider?> GetByIdAsync(int id, bool IsIgnore = false);
        Task<ServiceProvider?> GetByAppUserIdAsync(string appUserId, bool IsIgnore = false);
        Task<IEnumerable<ServiceProvider>> GetAllAsync(bool IsIgnore = false);
        Task<IEnumerable<ServiceProvider>> GetByProviderTypeAsync(ServiceProviderType providerType, bool IsIgnore = false);
        Task<IEnumerable<ServiceProvider>> GetTopRatedAsync(int count, bool IsIgnore = false);
        Task<ServiceProvider> AddAsync(ServiceProvider serviceProvider);
        Task<ServiceProvider> UpdateAsync(ServiceProvider serviceProvider);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByAppUserIdAsync(string appUserId);    
        Task<bool> ExistsAsync(int id);
    }
}
