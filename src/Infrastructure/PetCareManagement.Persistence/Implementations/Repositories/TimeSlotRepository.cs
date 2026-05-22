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
    internal class TimeSlotRepository : Repository<TimeSlot>, ITimeSlotRepository
    {
        public TimeSlotRepository(AppDbContext context) : base(context) { }

        public async Task<bool> ExistWithTimeRangeAsync(TimeOnly startTime, TimeOnly endTime, long? id = null)
        {
            if (id.HasValue)
            {
                return await AnyAsync(ts =>
                    ts.StartTime == startTime &&
                    ts.EndTime == endTime &&
                    ts.Id != id.Value);
            }

            return await AnyAsync(ts =>
                ts.StartTime == startTime &&
                ts.EndTime == endTime);
        }


        public async Task<int> GetCountActiveAsync()
        {
            return await GetAll(filter:ts=>!ts.IsDeleted).CountAsync();
        }

        public async Task<int> GetCountArchivedAsync()
        {
            return await GetAll(filter:ts=>ts.IsDeleted, isIgnore:true).CountAsync();
        }

        public async Task<bool> HasAnyAppointmentAsync(long id)
        {
            return await _context.Set<Appointment>()
                         .AnyAsync(a => a.TimeSlotId == id);
        }

      
    }
}
