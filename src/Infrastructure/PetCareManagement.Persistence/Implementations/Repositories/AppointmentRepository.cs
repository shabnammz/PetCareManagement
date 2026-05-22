using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using PetCareManagement.Persistence.Implementations.Repositories.Generic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Repositories
{
    internal class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(AppDbContext context) : base(context) { }

        public async Task<Appointment?> GetByIdWithDetailsAsync(long id)
        {
            return await _dbSet
                .Include(a => a.Customer)
                .Include(a => a.ServiceProvider)
                .Include(a => a.TimeSlot)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public IQueryable<Appointment> GetAllWithDetails()
        {
            return _dbSet
                .Include(a => a.Customer)
                .Include(a => a.ServiceProvider)
                .Include(a => a.TimeSlot);
        }
    }
}
