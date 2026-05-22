using FluentValidation;
using PetCareManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.Validators.Subscriptions
{
    public class ChangePlanRequestValidator:AbstractValidator<ChangePlanRequestDto>
    {
        public ChangePlanRequestValidator()
        {
            RuleFor(x => x.NewPlanId)
               .GreaterThan(0)
               .WithMessage("NewPlanId must be greater than 0.");
        }
    }
}
