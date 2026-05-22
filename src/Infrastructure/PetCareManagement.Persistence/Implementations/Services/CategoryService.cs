using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CategoryService(IMapper mapper, ICategoryRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task CreateAsync(PostCategoryDto categoryDto)
        {
            bool result = await _repository.AnyAsync(c => c.Name == categoryDto.Name);
            if (result)    throw new AlreadyExistsException("Category already exists.");

            Category category = _mapper.Map<Category>(categoryDto);
            _repository.Add(category);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            Category category = await _repository.GetByIdAsync(id, isIgnore: true);
            if (category is null) 
                throw new NotFoundException("Category not found");

            _repository.Delete(category);
            await _repository.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<GetCategoryItemDto>> GetAllArchivedAsync(int page, int take)
        {
            var categories = await _repository
                             .GetAll(
                                 filter: c => c.IsDeleted,
                                 sort: c => c.Name,
                                 isIgnore: true,
                                 page: page,
                                 take: take,
                                 includes: nameof(Category.Products))
                                 .ToListAsync();
            return _mapper.Map<IReadOnlyList<GetCategoryItemDto>>(categories);
        }

        public async Task<IReadOnlyList<GetCategoryItemDto>> GetAllAsync(int page, int take)
        {
            var categories = await _repository
                             .GetAll(
                                 filter: c => !c.IsDeleted,   
                                 sort: c => c.Name,
                                 page: page,
                                 take: take,
                                 includes: nameof(Category.Products))
                             .ToListAsync();
            return _mapper.Map<IReadOnlyList<GetCategoryItemDto>>(categories);
        }

        public async Task<GetCategoryDetailsDto> GetByIdAsync(long id)
        {
            Category category = await _repository.GetByIdAsync(id, false,false,nameof(Category.Products));
            if (category is null)  throw new NotFoundException("Category not found");
            return _mapper.Map<GetCategoryDetailsDto>(category);
        }

         
        public async Task RestoreAsync(long id)
        {
            Category category = await _repository.GetByIdAsync(id, isIgnore:true);
            if (category is null) 
                throw new NotFoundException("Category not found");

            category.IsDeleted = false;
            _repository.Update(category);
            await _repository.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(long id)
        {
            Category category = await _repository.GetByIdAsync(id);
            if (category is null) 
                throw new NotFoundException("Category not found");

            category.IsDeleted = true;
            _repository.Update(category);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(long id, PutCategoryDto categoryDto)
        {
            bool result = await _repository.AnyAsync(c => c.Name == categoryDto.Name && c.Id != id);
            if (result)  throw new AlreadyExistsException("Category already exists.");

            Category category = await _repository.GetByIdAsync(id);
            if (category is null) 
                throw new NotFoundException("Category not found");
            category = _mapper.Map(categoryDto, category);
            _repository.Update(category);
            await _repository.SaveChangesAsync();
        }
    }
}
