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

    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<PostProductDto, Product>()
            .ForMember(dest => dest.ProductImages, opt => opt.Ignore());

            CreateMap<PutProductDto, Product>()
                .ForMember(dest => dest.ProductImages, opt => opt.Ignore());

            CreateMap<Product, GetProductListDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.SpeciesName,
                    opt => opt.MapFrom(src => src.PetSpecies != null ? src.PetSpecies.Name : null))
                .ForMember(dest => dest.MainImage,
                    opt => opt.MapFrom(src => src.ProductImages != null ? src.ProductImages.FirstOrDefault(x => x.IsPrimary).ImageName : null));

            CreateMap<Product, GetProductDetailsDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.SpeciesName,
                    opt => opt.MapFrom(src => src.PetSpecies != null ? src.PetSpecies.Name : null))
                .ForMember(dest => dest.MainImage,
                    opt => opt.MapFrom(src => src.ProductImages != null ? src.ProductImages.FirstOrDefault(x => x.IsPrimary).ImageName : null))
                .ForMember(dest => dest.OtherImages,
                    opt => opt.MapFrom(src => src.ProductImages != null ? src.ProductImages.Where(x => !x.IsPrimary).ToList() : null));

            CreateMap<Product, GetProductInCategoryDto>();

            CreateMap<ProductImage, ProductImageInProductDto>();
        }
    }
}
