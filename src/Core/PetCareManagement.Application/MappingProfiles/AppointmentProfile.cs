using AutoMapper;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.MappingProfiles
{
    public class AppointmentProfile:Profile
    {
        public AppointmentProfile()
        {
            CreateMap<PostAppointmentDto, Appointment>();

            CreateMap<PutAppointmentDto, Appointment>();

            CreateMap<Appointment, GetAppointmentItemDto>()
                .ForMember(d => d.CustomerName, o => o.MapFrom(s => s.Customer.AppUser.Name))
                .ForMember(d => d.ServiceProviderName, o => o.MapFrom(s => s.ServiceProvider.AppUser.Name))
                .ForMember(d => d.TimeSlotName, o => o.MapFrom(s => s.TimeSlot.DisplayName));

            CreateMap<Appointment, GetAppointmentDto>();

            CreateMap<Appointment, GetAppointmentInCustomerDto>();

            CreateMap<Appointment, GetAppointmentInServiceProviderDto>();

        }
    }
}
