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
    internal class PetBreedRepository : Repository<PetBreed>, IPetBreedRepository
    {
        public PetBreedRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByNameAndSpeciesAsync(string name, long speciesId, long? excludeId = null)
        {
            var query = _dbSet.Where(pb => pb.Name.ToLower() == name.ToLower()
                                 && pb.PetSpeciesId == speciesId && !pb.IsDeleted);

            if (excludeId.HasValue)
                query = query.Where(pb => pb.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<PetBreed>> GetAllWithSpeciesAsync()
        {
            return await _dbSet.Include(pb => pb.PetSpecies)
                                .OrderBy(pb => pb.PetSpecies.Name)
                                .ThenBy(pb => pb.Name)
                                .ToListAsync();
        }

        public async Task<PetBreed?> GetByIdWithSpeciesAsync(long id)
        {
            return await _dbSet.Include(pb => pb.PetSpecies)
                           .FirstOrDefaultAsync(pb => pb.Id == id);
        }

        public async Task<IEnumerable<PetBreed>> GetBySpeciesIdAsync(long speciesId)
        {
            return await _dbSet.Include(pb => pb.PetSpecies)
                             .Where(pb => pb.PetSpeciesId == speciesId)
                             .OrderBy(pb => pb.Name)
                             .ToListAsync();
        }

        public async Task<bool> IsUsedByPetsAsync(long id)
        {
            return await _context.Pets.AnyAsync(p => p.PetBreedId == id);
        }
    }
}
