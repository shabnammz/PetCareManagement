using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Appointments
{
    public class UpdateAppointmentDtoValidator: AbstractValidator<PutAppointmentDto>
    {
        public UpdateAppointmentDtoValidator()
        {
            RuleFor(x => x.Id)
           .GreaterThan(0).WithMessage("Id is not correct");

            RuleFor(x => x.AppointmentDate)
            .NotEmpty().WithMessage("Appointment date can not be null.")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Appointment date can not be before today.");

            RuleFor(x => x.Notes)
                .MaximumLength(1000).WithMessage("Notes can only be maximum 1000 charecter.")
                .When(x => !string.IsNullOrEmpty(x.Notes));

            RuleFor(x => x.AppointmentType)
                .IsInEnum().WithMessage("Appointment type is not correct.");

            RuleFor(x => x.AppointmentStatus)
            .IsInEnum().WithMessage("Appointment status is not correct.");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Customer can not be null.");

            RuleFor(x => x.ServiceProviderId)
                .GreaterThan(0).WithMessage("Service provider can not be null.");

            RuleFor(x => x.TimeSlotId)
                .GreaterThan(0).WithMessage("Time slot can not be null.");
        }
    }
}
