#nullable enable
using DVLD.WinForms.Shared.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public sealed class ValidationService(IServiceProvider serviceProvider) : IValidationService
    {
        public FormErrorSet Validate<TModel>(TModel model, string fallbackMessage = "Please review the form and try again.")
        {
            IValidator<TModel> validator = serviceProvider.GetRequiredService<IValidator<TModel>>();
            return FormErrorSet.FromFluentValidation(validator.Validate(model), fallbackMessage);
        }
    }
}
