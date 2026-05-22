using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<Appointment?> GetByIdWithDetailsAsync(long id);
        IQueryable<Appointment> GetAllWithDetails();
    }
}
