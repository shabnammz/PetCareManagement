using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using PetCareManagement.Persistence.Implementations.Repositories.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Repositories
{
    internal class AdoptionRequestRepository : Repository<AdoptionRequest>, IAdoptionRequestRepository
    {
        public AdoptionRequestRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> HasPendingRequestAsync(long petId, long customerId)
        {
            return await _dbSet.AnyAsync(a =>
                a.PetId == petId &&
                a.CustomerId == customerId &&
                a.Status == AdoptionStatus.Pending);
        }
    }
}
