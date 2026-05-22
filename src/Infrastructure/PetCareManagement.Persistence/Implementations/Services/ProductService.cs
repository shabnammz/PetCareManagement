using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;
using PetCareManagement.Persistence.Implementations.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorageService;

        public ProductService(IMapper mapper, ICategoryRepository categoryRepository, IProductRepository repository, IFileStorageService fileStorageService)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
            _repository = repository;
            _fileStorageService = fileStorageService;
        }

        public async Task CreateProductAsync(PostProductDto productDto)
        {
            bool result = await _repository.AnyAsync(p => p.Name == productDto.Name);
            if (result)
                throw new AlreadyExistsException("Entity already exists");

            bool categoryResult = await _categoryRepository.AnyAsync(p => p.Id == productDto.CategoryId);
            if (!categoryResult)
                throw new NotFoundException("Category does not exist.");

            Product product = _mapper.Map<Product>(productDto);

            if (productDto.MainPhoto == null)
                throw new Domain.Exceptions.InvalidOperationException("Image is null");
            string mainImageName = await _fileStorageService.FileCreateAsync(productDto.MainPhoto);

            product.ProductImages = new List<ProductImage>
            {
                 new ProductImage { ImageName = mainImageName, IsPrimary = true }
            };
            if (productDto.OtherPhotos is not null)
            {
                foreach (var photo in productDto.OtherPhotos)
                {
                    string imageName = await _fileStorageService.FileCreateAsync(photo);
                    product.ProductImages.Add(new ProductImage { ImageName = imageName, IsPrimary = false });
                }
            }
            _repository.Add(product);
            await _repository.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<GetProductListDto>> GetAllArchivedAsync(int page, int take)
        {
            IReadOnlyList<Product> products = await _repository
                .GetAll(
                    filter: p => p.IsDeleted,
                    null,
                    false,
                    true,
                    false,
                    page,
                    take,
                    new string[] { nameof(Product.Category), nameof(Product.PetSpecies), nameof(Product.ProductImages) })
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<GetProductListDto>>(products);
        }

        public async Task<IReadOnlyList<GetProductListDto>> GetAllAsync(int page, int take)
        {
            IReadOnlyList<Product> products = await _repository
                .GetAll(
                    null, 
                    null, 
                    false, 
                    false, 
                    false, 
                    page, 
                    take,
                    new string[] { nameof(Product.Category), nameof(Product.PetSpecies), nameof(Product.ProductImages) })
                .ToListAsync();

            return _mapper.Map<IReadOnlyList<GetProductListDto>>(products);
        }
         
        public async Task<GetProductDetailsDto> GetByIdAsync(long id)
        {
            Product product = await _repository.GetByIdAsync( id, isIgnore: false, asNoTracking: true, nameof(Product.Category), nameof(Product.PetSpecies), nameof(Product.ProductImages));
            if (product is null)
                throw new NotFoundException("Entity not found.");

            return _mapper.Map<GetProductDetailsDto>(product);
        }


        public async Task HardDeleteAsync(long id)
        {
            Product product = await _repository.GetByIdAsync(id, isIgnore: true, includes: nameof(Product.ProductImages));
            if (product is null)
                throw new NotFoundException("Product not found.");
            if (product.ProductImages is not null)
                foreach (var img in product.ProductImages)
                    await _fileStorageService.FileDeleteAsync(img.ImageName);
            _repository.Delete(product);
            await _repository.SaveChangesAsync();
        }

        public async Task RestoreAsync(long id)
        {
            Product product = await _repository.GetByIdAsync(id, isIgnore: true);
            if (product is null)
                throw new NotFoundException("Product not found.");

            product.IsDeleted = false;
            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(long id)
        {
            Product product = await _repository.GetByIdAsync(id);
            if (product is null)
                throw new NotFoundException("Entity not found.");
            product.IsDeleted = true;
            _repository.Update(product);
            await _repository.SaveChangesAsync();
             
        }

        public async Task UpdateProductAsync(long id, PutProductDto productDto)
        {
            bool result = await _repository.AnyAsync(p => p.Name == productDto.Name && p.Id != id);
            if (result)
                throw new AlreadyExistsException("Product already exist.");

            bool categoryResult = await _categoryRepository.AnyAsync(p => p.Id == productDto.CategoryId);
            if (!categoryResult)
                throw new NotFoundException("Category does not exist.");

            Product product = await _repository.GetByIdAsync( id, false, false, nameof(Product.Category), nameof(Product.PetSpecies), nameof(Product.ProductImages));

            if (product is null)
                throw new NotFoundException("Product not found.");

            _mapper.Map(productDto, product);
            if (productDto.MainPhoto is not null)
            {
                var primary = product.ProductImages?.FirstOrDefault(x => x.IsPrimary);
                if (primary is not null)
                    await _fileStorageService.FileDeleteAsync(primary.ImageName);

                string newMain = await _fileStorageService.FileCreateAsync(productDto.MainPhoto);
                if (primary is not null)
                    primary.ImageName = newMain;
                else
                    product.ProductImages!.Add(new ProductImage { ImageName = newMain, IsPrimary = true });
            }

            if (productDto.OtherPhotos is not null)
            {
                var others = product.ProductImages?.Where(x => !x.IsPrimary).ToList();
                if (others is not null)
                    foreach (var img in others)
                    {
                        await _fileStorageService.FileDeleteAsync(img.ImageName);
                        product.ProductImages!.Remove(img);
                    }

                foreach (var photo in productDto.OtherPhotos)
                {
                    string imageName = await _fileStorageService.FileCreateAsync(photo);
                    product.ProductImages!.Add(new ProductImage { ImageName = imageName, IsPrimary = false });
                }
            }
            _repository.Update(product);
            await _repository.SaveChangesAsync();
        }
    }
}
