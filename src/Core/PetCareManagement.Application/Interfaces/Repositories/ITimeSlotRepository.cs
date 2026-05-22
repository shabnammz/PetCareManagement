using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Interfaces.Repositories
{
    public interface ITimeSlotRepository:IRepository<TimeSlot>
    {
        Task<int> GetCountActiveAsync();
        Task<int> GetCountArchivedAsync();
        Task<bool> HasAnyAppointmentAsync(long id);
        Task<bool> ExistWithTimeRangeAsync(TimeOnly startTime, TimeOnly endTime, long? id = null);

    }
}
