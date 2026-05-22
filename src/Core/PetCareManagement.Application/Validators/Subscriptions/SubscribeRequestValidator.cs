using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Subscriptions
{
    public class SubscribeRequestValidator:AbstractValidator<SubscribeRequestDto>
    {
        public SubscribeRequestValidator()
        {
            RuleFor(x => x.PlanId)
                .GreaterThan(0)
                .WithMessage("PlanId must be greater than 0.");
        }
    }
}
