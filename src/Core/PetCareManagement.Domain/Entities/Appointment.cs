using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Domain.Entities
{
    public class Appointment:SoftDeletableBaseEntity
    {
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; } = AppointmentStatus.Confirmed;
        public AppointmentType AppointmentType { get; set; }


        //relational
        public long CustomerId { get; set; }
        public Customer Customer { get; set; }
        public long ServiceProviderId { get; set; }
        public ServiceProvider ServiceProvider { get; set; }
        public long TimeSlotId { get; set; }
        public TimeSlot TimeSlot { get; set; }

    }
}
