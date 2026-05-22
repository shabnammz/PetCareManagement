using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class PutAppointmentDto
    {
        public long Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public string? Notes { get; set; }
        public AppointmentType AppointmentType { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; }
        public string? CancellationReason { get; set; }
        public long CustomerId { get; set; }
        public long ServiceProviderId { get; set; }
        public long TimeSlotId { get; set; }
    }
}
