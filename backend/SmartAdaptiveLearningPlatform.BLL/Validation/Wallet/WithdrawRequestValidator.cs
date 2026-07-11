using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WithdrawRequestValidator : AbstractValidator<WithdrawRequestDto>
    {
        public WithdrawRequestValidator()
        {
            RuleFor(x => x.InstructorId)
                .NotEmpty().WithMessage("Instructor ID is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Withdrawal amount must be greater than zero.");

            RuleFor(x => x.PayoutMethod)
                .NotEmpty().WithMessage("Payout method is required.");

            RuleFor(x => x.PayoutDetails)
                .NotEmpty().WithMessage("Payout details are required.");
        }
    }
}
