using FluentValidation;
using PetCareManagement.Application.DTOs.RegistrationCodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.RegistrationCodes
{
    public class PostRegistrationCodeDtoValidator:AbstractValidator<PostRegistrationCodeDto>
    {
        public PostRegistrationCodeDtoValidator()
        {
            RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required.")
            .MinimumLength(5).WithMessage("Code must be at least 5 charecters.")
            .MaximumLength(50).WithMessage("Code can not be more than 50 charecters.")
            .Matches(@"^[A-Z0-9]+$").WithMessage("Code can only contain uppercase letters and numbers.");
        }
    }
}
