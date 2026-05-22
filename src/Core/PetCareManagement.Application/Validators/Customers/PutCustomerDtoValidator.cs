using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Customers
{
    public class PutCustomerDtoValidator: AbstractValidator<PutCustomerDto>
    {
        public PutCustomerDtoValidator()
        {
            RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id is not correct");

            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name can not be empty")
            .MaximumLength(50).WithMessage("Name must be maximum 50 charecter.")
            .MinimumLength(2).WithMessage("Name must be minimum 2 charecter.")
            .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$").WithMessage("Name can only contain of letters.");

            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage("Surname can not be empty")
                .MaximumLength(50).WithMessage("Name must be maximum 50 charecter.")
                .MinimumLength(2).WithMessage("Name must be minimum 2 charecter.")
                .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$").WithMessage("Name can only contain of letters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number can not be empty")
                .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Phone number is not in correct format.");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Email is not in correct format.")
                .When(x => !string.IsNullOrEmpty(x.Email));
        }
    }
}
