using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators
{
    public class PostCategoryDtoValidator : AbstractValidator<PostCategoryDto>
    {
        private const int MAX_LIMIT = 150;
        private const int MIN_LIMIT = 2;
        public PostCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(MAX_LIMIT).WithMessage($"Name must be less than {MAX_LIMIT} charecter.")
                .MinimumLength(MIN_LIMIT).WithMessage($"Name must be greater than {MIN_LIMIT} charecter.")
                .Matches(@"^[a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s]+$");

        }
    }
}
