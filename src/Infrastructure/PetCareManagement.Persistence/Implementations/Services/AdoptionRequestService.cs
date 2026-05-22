using AutoMapper;
using PetCareManagement.Application.DTOs.AdoptionRequests;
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
    internal class AdoptionRequestService : IAdoptionRequestService
    {
        private readonly IAdoptionRequestRepository _repository;
        private readonly IMapper _mapper;

        public AdoptionRequestService(IMapper mapper, IAdoptionRequestRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task CancelAsync(long id, long customerId)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
                throw new NotFoundException($"Adoption request with id {id} not found.");

            if (entity.CustomerId != customerId)
                throw new ForbiddenException("You are not allowed to cancel this request.");

            if (entity.Status != AdoptionStatus.Pending)
                throw new Domain.Exceptions.InvalidOperationException("Only pending requests can be cancelled.");

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task CreateAsync(PostAdoptionRequestDto dto, long customerId)
        {
            bool petExists = await _repository.AnyAsync(a => a.PetId == dto.PetId);
            if (!petExists)
                throw new NotFoundException($"Pet with id {dto.PetId} not found.");

            bool hasPendingRequest = await _repository.HasPendingRequestAsync(dto.PetId, customerId);
            if (hasPendingRequest)
                throw new AlreadyExistsException("You already have an active request for this pet.");

            var entity = _mapper.Map<AdoptionRequest>(dto);
            entity.CustomerId = customerId;
            _repository.Add(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
                throw new NotFoundException($"Adoption request with id {id} not found.");

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();
        }

        public async Task<IQueryable<GetAdoptionRequestItemDto>> GetAllAsync()
        {
            var query = _repository.GetAll(
                asNoTracking: true,
                includes: [nameof(AdoptionRequest.Pet), nameof(AdoptionRequest.Customer)]
                );
            return _mapper.ProjectTo<GetAdoptionRequestItemDto>(query);
        }

        public async Task<GetAdoptionRequestDto> GetByIdAsync(long id, long customerId, bool isAdmin)
        {
            var entity = await _repository.GetByIdAsync(id, asNoTracking: true,
                includes: [nameof(AdoptionRequest.Pet), nameof(AdoptionRequest.Customer)]);

            if (entity is null)
                throw new NotFoundException($"Adoption request with id {id} not found. ");

            if (!isAdmin && entity.CustomerId != customerId)
                throw new ForbiddenException("You are not allowed to view this request.");

            return _mapper.Map<GetAdoptionRequestDto>(entity);
        }

        public async Task UpdateStatusAsync(long id, UpdateAdoptionStatusDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity is null)
                throw new NotFoundException($"Adoption with id {id} request not found.");
            if (entity.Status == dto.Status)
                throw new Domain.Exceptions.InvalidOperationException($"Adoption request is already in {dto.Status} status.");
            _mapper.Map(dto, entity);
            _repository.Update(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
