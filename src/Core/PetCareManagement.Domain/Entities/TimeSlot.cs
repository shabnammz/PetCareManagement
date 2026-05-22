using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class TimeSlot:SoftDeletableBaseEntity
    {
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string DisplayName => $"{StartTime} - {EndTime}";

        //relational
        public ICollection<ServiceProviderTimeSlot>? ServiceProviderTimeSlots { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}
