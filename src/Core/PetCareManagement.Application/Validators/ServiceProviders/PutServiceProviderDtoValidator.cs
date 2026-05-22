using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.ServiceProviders
{
    public class PutServiceProviderDtoValidator:AbstractValidator<PutServiceProviderDto>
    {
        public PutServiceProviderDtoValidator()
        {
            RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id is not correct");

            RuleFor(x => x.ExperienceYears)
           .GreaterThanOrEqualTo(0).WithMessage("Experience years can not be negative number.")
           .LessThanOrEqualTo(50).WithMessage("Experience years can not be greater than 50.");

            RuleFor(x => x.ProviderType)
                .IsInEnum().WithMessage("Service type is not correct.");

            RuleFor(x => x.Info)
                .MaximumLength(1024).WithMessage("Info can be maximum 1024 charecter.")
                .When(x => !string.IsNullOrEmpty(x.Info));
        }
    }
}
