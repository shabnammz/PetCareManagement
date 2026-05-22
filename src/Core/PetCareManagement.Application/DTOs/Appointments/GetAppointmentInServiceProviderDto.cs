using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetAppointmentInServiceProviderDto
    {
        public long Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public AppointmentType AppointmentType { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; }
        public GetCustomerInAppointmentDto Customer { get; set; }
        public GetTimeSlotInAppointmentDto TimeSlot { get; set; }
    }
}
