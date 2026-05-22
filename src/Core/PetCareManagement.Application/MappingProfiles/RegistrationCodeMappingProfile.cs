using AutoMapper;
using PetCareManagement.Application.DTOs.RegistrationCodes;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.MappingProfiles
{
    public class RegistrationCodeMappingProfile:Profile
    {
        public RegistrationCodeMappingProfile()
        {
            CreateMap<PostRegistrationCodeDto, RegistrationCode>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.IsUsed, opt => opt.Ignore())
            .ForMember(dest => dest.UsedByServiceProviderId, opt => opt.Ignore())
            .ForMember(dest => dest.UsedAt, opt => opt.Ignore())
            .ForMember(dest => dest.ServiceProvider, opt => opt.Ignore());

            CreateMap<RegistrationCode, RegistrationCodeListDto>()
                .ForMember(dest => dest.UsedByName, opt => opt.MapFrom(src => src.ServiceProvider != null ? 
                $"{src.ServiceProvider.AppUser.Name} {src.ServiceProvider.AppUser.Surname}" : null));
        }
    }
}
