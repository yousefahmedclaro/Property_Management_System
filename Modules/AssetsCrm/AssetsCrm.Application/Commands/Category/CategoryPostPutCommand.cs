using System;
using System.Collections.Generic;
using System.Text;
using Claro.Application.Common.Models;
using FluentValidation;

namespace PropertyCrm.Application.Commands.Category
{
    public class CategoryPostPutCommand
    {
        public LocalizedStringDto Name { get; set; }

        public class CommonValidator<T> : AbstractValidator<T> where T : CategoryPostPutCommand
        {
            public CommonValidator(IPropertyCrmDbContext context)
            {
                RuleFor(x => x.Name)
                    .NotNull()
                    .WithMessage("Name is required.");

                RuleFor(x => x.Name.Ar)
                    .NotEmpty()
                    .WithMessage("Arabic name is required.")
                    .MaximumLength(100)
                    .WithMessage("Arabic name must not exceed 100 characters.");

                RuleFor(x => x.Name.En)
                    .NotEmpty()
                    .WithMessage("English name is required.")
                    .MaximumLength(100)
                    .WithMessage("English name must not exceed 100 characters.");
            }
        }
    }

}
