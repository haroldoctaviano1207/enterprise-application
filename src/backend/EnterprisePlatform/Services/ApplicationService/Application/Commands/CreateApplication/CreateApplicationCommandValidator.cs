using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.ApplicationService.Application.Commands.CreateApplication
{
    public sealed class CreateApplicationCommandValidator : AbstractValidator<CreateApplicationCommand>
    {
        public CreateApplicationCommandValidator()
        {
            RuleFor(x => x.ApplicantName)
                .NotEmpty().WithMessage("Applicant name is required.")
                .MaximumLength(200).WithMessage("Applicant name must not exceed 200 characters.");

            RuleFor(x => x.ApplicationType)
                .NotEmpty().WithMessage("Application type is required.")
                .MaximumLength(100).WithMessage("Application type must not exceed 100 characters.");
        }
    }
}
