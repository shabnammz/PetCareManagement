using FluentValidation;
using PetCareManagement.Application.DTOs.AuthDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Auths
{
    public class RegisterCustomerDtoValidator:AbstractValidator<RegisterCustomerDto>
    {
        public RegisterCustomerDtoValidator()
        {
            RuleFor(u => u.Name)
               .NotEmpty().WithMessage("Name is required.")
               .MaximumLength(50).WithMessage("Name can not be more than 50 charecters.")
               .MinimumLength(3).WithMessage("Name can not be less than 3 charecters.")
               .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$");

            RuleFor(u => u.Surname)
                .NotEmpty().WithMessage("Surname is required.")
                .MaximumLength(50).WithMessage("Surname can not be more than 50 charecters")
                .MinimumLength(3).WithMessage("Surname can not be less than 3 charecters")
                .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.");

            RuleFor(x => x.Age)
                .InclusiveBetween(18, 100)
                .WithMessage("Age must be between 18 and 100.");

            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(256)
                .MinimumLength(4)
                .Matches(@"^\w+([-+.,]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");

            RuleFor(u => u.UserName)
                .NotEmpty().WithMessage("Username is required.")
                .MinimumLength(4).WithMessage("Username must be at least 4 charecters")
                .MaximumLength(256).WithMessage("Username can not exceed 256 charecters.")
                .Matches(@"^[a-zA-Z0-9_.]+$").WithMessage("Username can only contain letters, numbers and underscore and dot.");

            RuleFor(u => u.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 charecters.")
                .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches(@"[0-9]").WithMessage("Password must contain at least one digit");


            RuleFor(u => u.ConfirmPassword)
            .NotEmpty().WithMessage("Confirm password is required/");

            RuleFor(r => r)
                .Must(r => r.ConfirmPassword == r.Password);
        }
    }
}
