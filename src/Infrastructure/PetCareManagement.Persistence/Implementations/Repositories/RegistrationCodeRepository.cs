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
    internal class RegistrationCodeRepository : Repository<RegistrationCode>, IRegistrationCodeRepository
    {
        public RegistrationCodeRepository(AppDbContext context) : base(context)
        {
        }
    }
}
