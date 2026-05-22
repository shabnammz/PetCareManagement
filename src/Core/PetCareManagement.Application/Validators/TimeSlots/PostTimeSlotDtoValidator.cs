using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.TimeSlots
{
    public class PostTimeSlotDtoValidator:AbstractValidator<PostTimeSlotDto>
    {
        public PostTimeSlotDtoValidator()
        {
            RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time can not be empty.")
            .LessThan(x => x.EndTime).WithMessage("End time must be greater than start time.");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time can not be empty.")
                .GreaterThan(x => x.StartTime).WithMessage("End time must be greater than start time.");

            RuleFor(x => x)
                .Must(x => (x.EndTime.ToTimeSpan() - x.StartTime.ToTimeSpan()).TotalMinutes >= 30)
                .WithMessage("Time slot must be minimum 30  minutes or more.");
        }
    }
}
