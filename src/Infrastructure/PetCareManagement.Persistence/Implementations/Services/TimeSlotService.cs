using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Interfaces.Repositories;
using PetCareManagement.Application.Interfaces.Services;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Domain.Exceptions;

namespace PetCareManagement.Persistence.Implementations.Services
{
    internal class TimeSlotService : ITimeSlotService
    {
        private readonly ITimeSlotRepository _timeSlotRepository;
        private readonly IMapper _mapper;

        public TimeSlotService(ITimeSlotRepository timeSlotRepository, IMapper mapper)
        {
            _timeSlotRepository = timeSlotRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<GetTimeSlotItemDto>> GetAllActiveAsync(int page, int take)
        {
           var timeSlots = await _timeSlotRepository.GetAll(
                sort:null,
                filter: ts => ts.IsDeleted==false, 
                isDescending: false,
                isIgnore: false,
                asNoTracking: false, 
                page:page, 
                take:take).ToListAsync();
            return _mapper.Map<IEnumerable<GetTimeSlotItemDto>>(timeSlots);
        }
        public async Task<IEnumerable<GetTimeSlotItemDto>> GetAllArchivedAsync(int page, int take)
        {
            var timeSlots = await _timeSlotRepository.GetAll(
                sort: null,
                filter: ts => ts.IsDeleted,
                isDescending: false,
                isIgnore: true,
                asNoTracking: false,
                page: page,
                take: take).ToListAsync();
            return _mapper.Map<IEnumerable<GetTimeSlotItemDto>>(timeSlots);
        }
        public async Task<GetTimeSlotItemDto?> GetByIdAsync(long id)
        {
            var timeSlot = await _timeSlotRepository.GetByIdAsync(id);
            return _mapper.Map<GetTimeSlotItemDto>(timeSlot);
        }
        public async Task<GetTimeSlotItemDto> CreateAsync(PostTimeSlotDto dto)
        {
            if (dto.StartTime >= dto.EndTime)
            {
                throw new BadRequestException("Start time must be before end time.");
            }
            var exists = await _timeSlotRepository.ExistWithTimeRangeAsync(dto.StartTime, dto.EndTime);
            if (exists)
            {
                throw new AlreadyExistsException("Time slot with this time range already exists.");
            }
            var timeSlot = _mapper.Map<TimeSlot>(dto);
            _timeSlotRepository.Add(timeSlot);
            await _timeSlotRepository.SaveChangesAsync();
            return _mapper.Map<GetTimeSlotItemDto>(timeSlot);
        }
        public async Task UpdateAsync(long id, PutTimeSlotDto dto)
        {
            var timeSlot = await _timeSlotRepository.GetByIdAsync(id, isIgnore: false);
            if (timeSlot is null)
            {
                throw new NotFoundException($"Time slot with id {id} not found.");
            }
            if (dto.StartTime >= dto.EndTime)
            {
                throw new BadRequestException("Start time must be before end time.");
            }
            var exists = await _timeSlotRepository.ExistWithTimeRangeAsync(dto.StartTime, dto.EndTime, id);
            if (exists)
            {
                throw new AlreadyExistsException("Time slot with this time range already exists.");
            }
            timeSlot = _mapper.Map(dto, timeSlot);
            _timeSlotRepository.Update(timeSlot);
            await _timeSlotRepository.SaveChangesAsync();

        }
        public async Task DeleteAsync(long id)
        {
            var timeSlot = await _timeSlotRepository.GetByIdAsync(id, isIgnore: false);
            if (timeSlot is null)
            {
                throw new NotFoundException($"Time slot with id {id} not found.");
            }
            var hasAppointments = await _timeSlotRepository.HasAnyAppointmentAsync(id);
            if (hasAppointments)
            {
                throw new ConflictException("Cannot delete time slot with existing appointments.");
            }
            _timeSlotRepository.Delete(timeSlot);
            await _timeSlotRepository.SaveChangesAsync();
        }
        public async Task SoftDeleteAsync(long id)
        {
            var timeSlot = await _timeSlotRepository.GetByIdAsync(id, isIgnore: false);
            if (timeSlot is null)
                throw new NotFoundException($"Time slot with id {id} not found.");

            timeSlot.IsDeleted = true;
            _timeSlotRepository.Update(timeSlot);
            await _timeSlotRepository.SaveChangesAsync();
        }
        public async Task RestoreAsync(long id)
        {
            TimeSlot timeSlot = await _timeSlotRepository.GetByIdAsync(id, isIgnore: true);
            if (timeSlot is null)
                throw new NotFoundException($"Time slot with id {id} not found.");
            if (!timeSlot.IsDeleted)
                throw new BadRequestException($"Time slot with id {id} is not archived.");

            timeSlot.IsDeleted = false;
            _timeSlotRepository.Update(timeSlot);
            await _timeSlotRepository.SaveChangesAsync();

        }
    }
}
