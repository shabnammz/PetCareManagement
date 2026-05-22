using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using PetCareManagement.Persistence.Implementations.Repositories.Generic;

namespace PetCareManagement.Persistence.Implementations.Repositories
{
    internal class PetRepository : Repository<Pet>, IPetRepository
    {
        public PetRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> ExistsByNameAsync(string name, long? excludeId = null)
        {
            return await _dbSet
                .AnyAsync(p => p.Name.ToLower() == name.ToLower() &&
                               (!excludeId.HasValue || p.Id != excludeId.Value));
        }

        public async Task<IEnumerable<Pet>> GetAllArchivedWithDetailsAsync()
        {
            return await _dbSet
                .IgnoreQueryFilters()
                .Where(p => p.IsDeleted)
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Include(p => p.CurrentOwner)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pet>> GetAllWithDetailsAsync()
        {
            return await _dbSet
                .Where(p => !p.IsDeleted)
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Include(p => p.CurrentOwner)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pet>> GetAvailablePetsAsync()
        {
            return await _dbSet
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Where(p => p.PetStatus == PetStatus.Available)
                .ToListAsync();
        }

        public async Task<Pet?> GetByIdWithDetailsAsync(long id)
        {
            return await _dbSet
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Include(p => p.CurrentOwner)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Pet>> GetPetsByBreedAsync(long breedId)
        {
            return await _dbSet
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Where(p => p.PetBreedId == breedId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pet>> GetPetsBySpeciesAsync(long speciesId)
        {
            return await _dbSet
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Where(p => p.PetSpeciesId == speciesId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Pet>> GetPetsByStatusAsync(PetStatus status)
        {
            return await _dbSet
                .Include(p => p.PetSpecies)
                .Include(p => p.PetBreed)
                .Where(p => p.PetStatus == status)
                .ToListAsync();
        }

    }
}
