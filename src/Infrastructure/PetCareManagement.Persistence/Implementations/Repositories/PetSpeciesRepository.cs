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
    internal class PetSpeciesRepository : Repository<PetSpecies>, IPetSpeciesRepository
    {
        public PetSpeciesRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByNameAsync(string name, long? excludeId = null)
        {
            string normalizedName = name.ToLower().Trim();
            var query = _dbSet.Where(ps => !ps.IsDeleted && ps.Name.ToLower() == normalizedName);

            if (excludeId.HasValue)
                query = query.Where(ps => ps.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<PetSpecies>> SearchByNameAsync(string search, int page, int take)
        {
            string normalizedSearch = search.ToLower().Trim();
            return await _dbSet.Where(ps => !ps.IsDeleted && ps.Name.ToLower().Contains(normalizedSearch))
                .OrderBy(ps => ps.Name)
                .Skip((page - 1) * take)
                .Take(take)
                .ToListAsync();
        }

    }
}
