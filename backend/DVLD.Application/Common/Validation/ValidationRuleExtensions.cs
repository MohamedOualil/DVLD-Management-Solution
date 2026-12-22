using DVLD.Contracts.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Common.Validation
{
    public static class ValidationRuleExtensions
    {
        public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
            this IRuleBuilderOptions<T, TProperty> rule,
            Error error)
        {
            return rule
                .WithErrorCode(error.code)
                .WithMessage(error.Name);
        }

        public static IRuleBuilderOptions<T, string?> MustBeValidPersonName<T>(
            this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(SharedValidationRules.IsValidPersonName);

        public static IRuleBuilderOptions<T, string?> MustBeValidNationalNo<T>(
            this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(SharedValidationRules.IsValidNationalNo);

        public static IRuleBuilderOptions<T, string?> MustBeValidPhone<T>(
            this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(value => string.IsNullOrWhiteSpace(value) || SharedValidationRules.IsValidPhone(value));

        public static IRuleBuilderOptions<T, string?> MustBeValidEmail<T>(
            this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(SharedValidationRules.IsValidEmail);

        public static IRuleBuilderOptionsConditions<T, DateTime> MustBeValidDateOfBirth<T>(
            this IRuleBuilder<T, DateTime> ruleBuilder,
            int minAgeYears = SharedValidationRules.MinCitizenAgeYears,
            int maxAgeYears = SharedValidationRules.MaxCitizenAgeYears)
        {
            return ruleBuilder.Custom((dateOfBirth, context) =>
            {
                DateTime today = DateTime.UtcNow.Date;

                if (SharedValidationRules.IsDateOfBirthInFuture(dateOfBirth, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        DomainErrors.erPerson.InvalidBirth.Name)
                    {
                        ErrorCode = DomainErrors.erPerson.InvalidBirth.code
                    });
                    return;
                }

                if (SharedValidationRules.IsUnderMinimumAge(dateOfBirth, minAgeYears, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        DomainErrors.erPerson.UnderAge.Name)
                    {
                        ErrorCode = DomainErrors.erPerson.UnderAge.code
                    });
                    return;
                }

                if (SharedValidationRules.IsOlderThanMaximumAge(dateOfBirth, maxAgeYears, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        DomainErrors.erPerson.InvalidBirth.Name)
                    {
                        ErrorCode = DomainErrors.erPerson.InvalidBirth.code
                    });
                }
            });
        }
    }
}
