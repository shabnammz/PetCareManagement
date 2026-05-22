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
    public class PetMappingProfile : Profile
    {
        public PetMappingProfile()
        {
            CreateMap<PostPetDto, Pet>()
                .ForMember(dest => dest.Image, opt => opt.Ignore());

            CreateMap<PutPetDto, Pet>()
                .ForMember(dest => dest.Image, opt => opt.Ignore());

            CreateMap<Pet, GetPetItemDto>()
                .ForMember(dest => dest.PetSpeciesName,
                    opt => opt.MapFrom(src => src.PetSpecies.Name))
                .ForMember(dest => dest.PetBreedName,
                    opt => opt.MapFrom(src => src.PetBreed != null ? src.PetBreed.Name : null));

            CreateMap<Pet, GetPetDetailsDto>()
                .ForMember(dest => dest.PetSpeciesName,
                    opt => opt.MapFrom(src => src.PetSpecies.Name))
                .ForMember(dest => dest.PetBreedName,
                    opt => opt.MapFrom(src => src.PetBreed != null ? src.PetBreed.Name : null))
                .ForMember(dest => dest.CurrentOwnerName, opt => opt.MapFrom(src => src.CurrentOwner != null 
                    ? src.CurrentOwner.AppUser.Name + " " + src.CurrentOwner.AppUser.Surname : null));
        }
    }
}
