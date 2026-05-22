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
    public class PostPetSpeciesDtoValidator : AbstractValidator<PostPetSpeciesDto>
    {
        public PostPetSpeciesDtoValidator()
        {
            RuleFor(x => x.Name)
           .NotEmpty().WithMessage("Name is required")
           .MaximumLength(35).WithMessage("Name can not more than 35 characters")
           .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$").WithMessage("Name can only contain of letters and spaces.");


            When(x => x.PetIcon != null, () =>
            {
                RuleFor(x => x.PetIcon)
                    .Must(file => file!.ValidateType("image"))
                        .WithMessage("File type must be only image.")
                    .Must(file => file!.ValidateSize(FileSize.MB, 2))
                        .WithMessage("File size must be maximum 2 MB.");
            });
        }
    }
}
