using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators
{
    public class PostPetBreedDtoValidator:AbstractValidator<PostPetBreedDto>
    {
        public PostPetBreedDtoValidator()
        {
            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Breed name is required.")
            .MaximumLength(100).WithMessage("Breed name cannot be more than 100 charecters.");

            RuleFor(x => x.PetSpeciesId)
                .GreaterThan(0).WithMessage("Correct pet species must be selected.");

        }
    }
}
