using AutoMapper;
using PetCareManagement.Application.DTOs.AdoptionRequests;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.MappingProfiles
{
    public class AdoptionRequestProfile : Profile
    {
        public AdoptionRequestProfile()
        {
            CreateMap<AdoptionRequest, GetAdoptionRequestDto>();

            CreateMap<AdoptionRequest, GetAdoptionRequestItemDto>()
                .ForMember(dest => dest.PetName, opt => opt.MapFrom(src => src.Pet.Name))
                .ForMember(dest => dest.CustomerFullName, opt => opt.MapFrom(src => $"{src.Customer.AppUser.Name} {src.Customer.AppUser.Surname}"));

            CreateMap<AdoptionRequest, GetAdoptionRequestInCustomerDto>();

            CreateMap<AdoptionRequest, GetAdoptionRequestInPetDto>();

            CreateMap<Pet, GetPetInAdoptionRequestDto>();

            CreateMap<Customer, GetCustomerInAdoptionRequestDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.AppUser.Name} {src.AppUser.Surname}"));

            CreateMap<PostAdoptionRequestDto, AdoptionRequest>()
                .ForMember(dest => dest.RequestDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => AdoptionStatus.Pending));

            CreateMap<UpdateAdoptionStatusDto, AdoptionRequest>()
                .ForMember(dest => dest.ApprovalDate, opt => opt.MapFrom(src => src.Status == AdoptionStatus.Approved ? DateTime.UtcNow : (DateTime?)null))
                .ForMember(dest => dest.RejectionDate, opt => opt.MapFrom(src => src.Status == AdoptionStatus.Rejected ? DateTime.UtcNow : (DateTime?)null))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
