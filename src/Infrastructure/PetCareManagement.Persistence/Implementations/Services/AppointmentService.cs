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
    public class AppointmentService : IAppointmentService
    {
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetAppointmentItemDto>> GetAllAsync()
        {
            var appointments = await _repository
                .GetAllWithDetails()
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<GetAppointmentItemDto>>(appointments);
        }

        public async Task<GetAppointmentDto> GetByIdAsync(long id)
        {
            var appointment = await _repository.GetByIdWithDetailsAsync(id);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id  {id}  was not found.");

            return _mapper.Map<GetAppointmentDto>(appointment);
        }

        public async Task CreateAsync(PostAppointmentDto dto, string appUserId)
        {
            bool slotTaken = await _repository.AnyAsync(a =>
                a.ServiceProviderId == dto.ServiceProviderId &&
                a.AppointmentDate == dto.AppointmentDate &&
                a.TimeSlotId == dto.TimeSlotId);

            if (slotTaken)
                throw new ConflictException("This time slot is already booked.");

            var appointment = _mapper.Map<Appointment>(dto);
            appointment.AppUserId = appUserId;
            appointment.CustomerId = 5;
            appointment.AppointmentStatus = AppointmentStatus.Confirmed;

            _repository.Add(appointment);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAsync(PutAppointmentDto dto)
        {
            var appointment = await _repository.GetByIdAsync(dto.Id);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id {dto.Id} was not found.");

            bool slotChanged = appointment.TimeSlotId != dto.TimeSlotId ||
                               appointment.AppointmentDate != dto.AppointmentDate ||
                               appointment.ServiceProviderId != dto.ServiceProviderId;

            if (slotChanged)
            {
                bool slotTaken = await _repository.AnyAsync(a =>
                    a.Id != dto.Id &&
                    a.ServiceProviderId == dto.ServiceProviderId &&
                    a.AppointmentDate == dto.AppointmentDate &&
                    a.TimeSlotId == dto.TimeSlotId);

                if (slotTaken)
                    throw new ConflictException("This time slot is already booked.");
            }

            if (dto.AppointmentStatus != AppointmentStatus.Cancelled &&
                dto.CancellationReason is not null)
                throw new BadRequestException("CancellationReason can only be provided when status is Cancelled.");

            _mapper.Map(dto, appointment);
            _repository.Update(appointment);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id {id} was not found.");

            _repository.Delete(appointment);
            await _repository.SaveChangesAsync();
        }

        public async Task CancelAsync(long id, string appUserId, string? cancellationReason)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id {id} was not found.");

            if (appointment.AppUserId != appUserId)
                throw new ForbiddenException("You do not have permission to cancel this appointment.");

            if (appointment.AppointmentStatus == AppointmentStatus.Cancelled)
                throw new BadRequestException("Appointment is already cancelled.");

            if (appointment.AppointmentStatus == AppointmentStatus.Completed)
                throw new BadRequestException("Completed appointments cannot be cancelled.");

            appointment.AppointmentStatus = AppointmentStatus.Cancelled;
            appointment.CancellationReason = cancellationReason;
            _repository.Update(appointment);
            await _repository.SaveChangesAsync();
        }

        public async Task MarkAsNoShowAsync(long id, string appUserId)
        {
            var appointment = await _repository.GetByIdAsync(id);
            if (appointment is null)
                throw new NotFoundException($"Appointment with id {id} was not found.");

            bool isOwnAppointment = await _repository.AnyAsync(a => a.Id == id && a.ServiceProvider.AppUserId == appUserId);
            if (!isOwnAppointment)
                throw new ForbiddenException("You do not have permission to update this appointment.");

            if (appointment.AppointmentStatus != AppointmentStatus.Confirmed)
                throw new BadRequestException("Only confirmed appointments can be marked as no-show.");

            appointment.AppointmentStatus = AppointmentStatus.NoShow;
            _repository.Update(appointment);
            await _repository.SaveChangesAsync();
        }
    }
}
