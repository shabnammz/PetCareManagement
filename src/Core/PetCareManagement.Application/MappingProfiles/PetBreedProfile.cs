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
    public class PetBreedProfile:Profile
    {
        public PetBreedProfile()
        {
            CreateMap<PetBreed, GetPetBreedDto>()
                .ForMember(dest => dest.PetSpeciesName,opt => opt.MapFrom(src => src.PetSpecies.Name));

            CreateMap<PetBreed, GetPetBreedListDto>()
                .ForMember(dest => dest.PetSpeciesName,opt => opt.MapFrom(src => src.PetSpecies.Name));

            CreateMap<PostPetBreedDto, PetBreed>();

            CreateMap<PutPetBreedDto, PetBreed>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));



        }
    }
}
