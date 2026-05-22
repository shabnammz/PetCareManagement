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
    public class TimeSlotProfile:Profile
    {
        public TimeSlotProfile()
        {

            CreateMap<TimeSlot, GetTimeSlotInAppointmentDto>()
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName));

            CreateMap<TimeSlot, GetTimeSlotItemDto>()
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName));

            CreateMap<PostTimeSlotDto, TimeSlot>();

            CreateMap<PutTimeSlotDto, TimeSlot>();
        }
    }
}
