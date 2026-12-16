#nullable enable
using DVLD.WinForms.Shared.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public sealed class ValidationService(IServiceProvider serviceProvider) : IValidationService
    {
        public FormErrorSet Validate<TModel>(TModel model, string fallbackMessage = "Please review the form and try again.")
        {
            IValidator<TModel> validator = serviceProvider.GetRequiredService<IValidator<TModel>>();
            FluentValidation.Results.ValidationResult result = validator.Validate(model);

            if (result.IsValid)
                return FormErrorSet.Empty;

            return FormErrorSet.Create(
                result.Errors
                    .Where(failure => failure is not null)
                    .Select(failure => ((string?)failure.PropertyName, failure.ErrorMessage)),
                fallbackMessage);
        }
    }
}
