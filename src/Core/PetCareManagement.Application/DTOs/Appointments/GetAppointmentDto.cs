using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetAppointmentDto
    {
        public long Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public string? Notes { get; set; }
        public string? CancellationReason { get; set; }
        public AppointmentType AppointmentType { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public GetCustomerInAppointmentDto Customer { get; set; }
        public GetServiceProviderInAppointmentDto ServiceProvider { get; set; }
        public GetTimeSlotInAppointmentDto TimeSlot { get; set; }
    }
}
