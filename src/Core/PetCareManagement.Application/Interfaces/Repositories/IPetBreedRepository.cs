using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface IPetBreedRepository:IRepository<PetBreed>
    {
        Task<PetBreed?> GetByIdWithSpeciesAsync(long id);
        Task<IEnumerable<PetBreed>> GetAllWithSpeciesAsync();
        Task<IEnumerable<PetBreed>> GetBySpeciesIdAsync(long speciesId);
        Task<bool> ExistsByNameAndSpeciesAsync(string name, long speciesId, long? excludeId = null);
        Task<bool> IsUsedByPetsAsync(long id);
    }
}
