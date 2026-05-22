using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface IPetSpeciesRepository:IRepository<PetSpecies>
    {
        Task<bool> ExistsByNameAsync(string name, long? excludeId = null);
        Task<IEnumerable<PetSpecies>> SearchByNameAsync(string search, int page, int take);
    }
}
