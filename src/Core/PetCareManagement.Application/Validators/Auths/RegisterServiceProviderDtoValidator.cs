using FluentValidation;
using PetCareManagement.Application.DTOs.AuthDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Auths
{
    public class RegisterServiceProviderDtoValidator:AbstractValidator<RegisterServiceProviderDto>
    {
        public RegisterServiceProviderDtoValidator()
        {
            RuleFor(u => u.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name can not be more than 50 charecters")
                .MinimumLength(3).WithMessage("Name can not be less than 3 charecters")
                .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$");

            RuleFor(u => u.Surname)
                .NotEmpty().WithMessage("Surname is required.")
                .MaximumLength(50).WithMessage("Surname can not be more than 50 charecters")
                .MinimumLength(3).WithMessage("Surname can not be less than 3 charecters")
                .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$");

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

            RuleFor(x => x.RegistrationCode)
            .NotEmpty().WithMessage("Registration code is required.")
            .MaximumLength(50).WithMessage("Registration code can not more than 50 charecters");

            RuleFor(x => x.PhoneNumber)
                           .NotEmpty().WithMessage("Phone number is required.")
                           .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.");

            RuleFor(x => x.ExperienceYears)
                .InclusiveBetween(0, 50).WithMessage("Experience years must be between 0 and 50");

            RuleFor(x => x.ProviderType)
                .IsInEnum().WithMessage("Invalid provider type");

            RuleFor(x => x.Info)
                .MaximumLength(500).WithMessage("Info can not be more than 500 charecters")
                .When(x => !string.IsNullOrEmpty(x.Info));
        }
    }
}
