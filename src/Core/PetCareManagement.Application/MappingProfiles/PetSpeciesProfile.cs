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
    public class PetSpeciesProfile:Profile
    {
        public PetSpeciesProfile()
        {
            CreateMap<PostPetSpeciesDto, PetSpecies>()
                .ForMember(dest => dest.PetIcon, opt => opt.Ignore());

            CreateMap<PutPetSpeciesDto, PetSpecies>()
                .ForMember(dest => dest.PetIcon, opt => opt.Ignore());

            CreateMap<PetSpecies, GetPetSpeciesItemDto>();

            CreateMap<PetSpecies, GetPetSpeciesDetailDto>()
                .ForMember(dest => dest.PetCount, opt => opt.MapFrom(src => src.Pets != null ? src.Pets.Count : 0))
                .ForMember(dest => dest.BreedCount, opt => opt.MapFrom(src => src.PetBreeds != null ? src.PetBreeds.Count : 0))
                .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products != null ? src.Products.Count : 0));
        }
    }   
}
