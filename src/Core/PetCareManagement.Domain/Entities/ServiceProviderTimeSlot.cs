using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class ServiceProviderTimeSlot
    {
        public bool IsAvailable { get; set; }

        //relational
        public long ServiceProviderId { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public long TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; }
    }
}
