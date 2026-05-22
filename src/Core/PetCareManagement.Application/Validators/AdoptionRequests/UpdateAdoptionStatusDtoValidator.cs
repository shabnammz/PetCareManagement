using FluentValidation;
using PetCareManagement.Application.DTOs.AdoptionRequests;
using PetCareManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.AdoptionRequests
{
    public class UpdateAdoptionStatusDtoValidator : AbstractValidator<UpdateAdoptionStatusDto>
    {
        public UpdateAdoptionStatusDtoValidator()
        {

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Wrong pet id.")
                .NotEqual(AdoptionStatus.Pending).WithMessage("Admin can not change adoption status to 'Pending'.");

            RuleFor(x => x.AdminNotes)
                .MaximumLength(512).WithMessage("Notes can not be more than 512 charecters.")
                .When(x => x.AdminNotes is not null);

            RuleFor(x => x.RejectionReason)
                .NotEmpty().WithMessage("Rejection reason is needed.")
                .MaximumLength(512).WithMessage("Rejection reason can not be more than 512 charecters.")
                .When(x => x.Status == AdoptionStatus.Rejected);

            RuleFor(x => x.RejectionReason)
                .Null().WithMessage("Rejection reason must be null in approval.")
                .When(x => x.Status == AdoptionStatus.Approved);
        }
    }
}
