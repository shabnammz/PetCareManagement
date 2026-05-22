using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface IPetRepository:IRepository<Pet>
    {
        Task<Pet?> GetByIdWithDetailsAsync(long id);
        Task<IEnumerable<Pet>> GetAllWithDetailsAsync();
        Task<IEnumerable<Pet>> GetAllArchivedWithDetailsAsync();
        Task<IEnumerable<Pet>> GetAvailablePetsAsync();
        Task<IEnumerable<Pet>> GetPetsBySpeciesAsync(long speciesId);
        Task<IEnumerable<Pet>> GetPetsByBreedAsync(long breedId);
        Task<IEnumerable<Pet>> GetPetsByStatusAsync(PetStatus status);
        Task<bool> ExistsByNameAsync(string name, long? excludeId = null);
    }
}
