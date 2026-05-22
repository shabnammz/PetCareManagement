using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Repositories
{
    public class ServiceProviderRepository : IServiceProviderRepository
    {
        private readonly AppDbContext _context;

        public ServiceProviderRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<ServiceProvider> AddAsync(ServiceProvider serviceProvider)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsByAppUserIdAsync(string appUserId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ServiceProvider>> GetAllAsync(bool IsIgnore = false)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceProvider?> GetByAppUserIdAsync(string appUserId, bool IsIgnore = false)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceProvider?> GetByIdAsync(int id, bool IsIgnore = false)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ServiceProvider>> GetByProviderTypeAsync(ServiceProviderType providerType, bool IsIgnore = false)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ServiceProvider>> GetTopRatedAsync(int count, bool IsIgnore = false)
        {
            throw new NotImplementedException();
        }

        public Task<ServiceProvider> UpdateAsync(ServiceProvider serviceProvider)
        {
            throw new NotImplementedException();
        }
    }
}
