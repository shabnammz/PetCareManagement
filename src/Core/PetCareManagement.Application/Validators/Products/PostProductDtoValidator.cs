using FluentValidation;
using PetCareManagement.Application.DTOs;
using PetCareManagement.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Products
{
    public class PostProductDtoValidator : AbstractValidator<PostProductDto>
    {
        private const int MAX_LIMIT = 150;
        private const int MIN_LIMIT = 2;
        public PostProductDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(MAX_LIMIT).WithMessage($"Name must be less than {MAX_LIMIT} charecter.")
                .MinimumLength(MIN_LIMIT).WithMessage($"Name must be greater than {MIN_LIMIT} charecter.")
                .Matches(@"^[0-9a-zA-ZəƏıİöÖüÜşŞçÇğĞ\s.,\-]+$");

            RuleFor(x => x.Description)
                .MaximumLength(1024).WithMessage("Description cannot exceed 1024 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.")
                .LessThan(999999.99m).WithMessage("Price cannot be greater than 999999.99.");


            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");

            RuleFor(x => x.SKU)
                .NotEmpty().WithMessage("SKU is required.")
                .MaximumLength(12).WithMessage("SKU cannot be greater than 12 characters.")
                .Matches("^[A-Z0-9-]+$").WithMessage("SKU can only contain uppercase letters, numbers, and hyphens.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Correct category is required");

            RuleFor(x => x.SpeciesId)
                .GreaterThan(0).When(x => x.SpeciesId.HasValue)
                .WithMessage("Species id must be correct.");


            RuleFor(x => x.MainPhoto)
                .NotNull().WithMessage("Main photo is required..")
                .Must(file => file.ValidateType("image")).WithMessage("File type must be only image.")
                .Must(file => file.ValidateSize(FileSize.MB, 2)).WithMessage("File size must be maximum 2 MB.");

            When(x => x.OtherPhotos != null, () =>
            {
                RuleFor(x => x.OtherPhotos)
                    .Must(photos => photos!.Count <= 8).WithMessage("Max photo count can be 8.")
                    .Must(photos => photos!.All(f => f.ValidateType("image"))).WithMessage("Files type must be only image.")
                    .Must(photos => photos!.All(f => f.ValidateSize(FileSize.MB, 2))).WithMessage("Files size must be maximum 2 MB.");
            });

        }

    }
}
