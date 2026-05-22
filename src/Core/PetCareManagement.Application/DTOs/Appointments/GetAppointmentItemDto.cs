using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs
{
    public class GetAppointmentItemDto
    {
        public long Id { get; set; }
        public DateOnly AppointmentDate { get; set; }
        public AppointmentType AppointmentType { get; set; }
        public AppointmentStatus AppointmentStatus { get; set; }
        public string CustomerName { get; set; }
        public string ServiceProviderName { get; set; }
        public string TimeSlotName { get; set; }
    }
}
