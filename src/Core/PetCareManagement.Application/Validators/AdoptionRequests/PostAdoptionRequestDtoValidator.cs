using FluentValidation;
using PetCareManagement.Application.DTOs.AdoptionRequests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.AdoptionRequests
{
    public class PostAdoptionRequestDtoValidator : AbstractValidator<PostAdoptionRequestDto>
    {
        public PostAdoptionRequestDtoValidator()
        {
            RuleFor(x => x.PetId)
                .GreaterThan(0).WithMessage("Ürong pet id.");

            RuleFor(x => x.Message)
                .MaximumLength(512).WithMessage("Message can not be more than 512 charecters..")
                .When(x => x.Message is not null);
        }
    }
}
