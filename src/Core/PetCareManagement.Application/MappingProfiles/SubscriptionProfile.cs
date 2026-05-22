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
    public class SubscriptionProfile:Profile
    {
        public SubscriptionProfile()
        {
            CreateMap<Subscription, SubscriptionResponseDto>()
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Plan, PlanResponseDto>()
                .ForMember(dest => dest.Currency,
                    opt => opt.MapFrom(src => src.Currency.ToString()))
                .ForMember(dest => dest.Interval,
                    opt => opt.MapFrom(src => src.Interval.ToString()))
                .ForMember(dest => dest.Services,
                    opt => opt.MapFrom(src => src.PlanServices.Select(ps => ps.Service)));

            CreateMap<Service, ServiceResponseDto>();
        }
    }
}
