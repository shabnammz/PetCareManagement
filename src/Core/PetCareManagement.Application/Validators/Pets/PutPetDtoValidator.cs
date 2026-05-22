using FluentValidation;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators
{
    public class PutPetDtoValidator:AbstractValidator<PutPetDto>
    {
        public PutPetDtoValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Pet name cannot be null.")
               .MaximumLength(50).WithMessage("Pet name cannot more than 50 characters.");

            RuleFor(x => x.Age)
                .GreaterThanOrEqualTo(0).WithMessage("Age cannot be negative.")
                .LessThanOrEqualTo(50).WithMessage("Age cannot be greater than 50 years old.");

            RuleFor(x => x.Description)
                .MaximumLength(1024).WithMessage("Description cannot be more than 1024 charecters.");

            RuleFor(x => x.Weight)
                .GreaterThan(0).WithMessage("Weight must be greater than 0.")
                .LessThanOrEqualTo(500).WithMessage("Weight must be less than 500.");

            RuleFor(x => x.PetStatus)
                .IsInEnum().WithMessage("Wrong Pet Status.");

            RuleFor(x => x.PetSpeciesId)
                .GreaterThan(0).WithMessage("Pet species must be chosen.");

            RuleFor(x => x.PetBreedId)
                .GreaterThan(0).When(x => x.PetBreedId.HasValue)
                .WithMessage("Wrong pet breed id/");

            RuleFor(x => x.CurrentOwnerId)
            .GreaterThan(0).When(x => x.CurrentOwnerId.HasValue)
            .WithMessage("Wrong owner id.");

            RuleFor(x => x.Image)
                .Must(file => file.ValidateType("image"))
                .WithMessage("File must be an image.")
                .Must(file => file.ValidateSize(FileSize.MB, 2))
                .WithMessage("Image size cannot exceed 2 MB.")
                .When(x => x.Image != null);
        }
    }
}
