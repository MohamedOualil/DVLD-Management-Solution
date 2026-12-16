using FluentValidation;
using System;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace DVLD.Contracts.Validation
{
    public static class SharedValidationRules
    {
        public const int MinRequiredNameLength = 2;
        public const int MaxNameLength = 20;
        public const int MinNationalNoLength = 2;
        public const int MaxNationalNoLength = 20;
        public const int MaxPhoneLength = 20;
        public const int MinPhoneDigits = 7;
        public const int MaxPhoneDigits = 15;
        public const int MaxEmailLength = 150;
        public const int MaxAddressPartLength = 100;
        public const int ZipCodeLength = 5;
        public const int MinCitizenAgeYears = 18;
        public const int MaxCitizenAgeYears = 120;
        public const int MinPasswordLength = 6;
        public const int MaxUsernameLength = 20;

        private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(200);
        private static readonly Regex NameRegex = new(@"^[\p{L}]+(?:[\s'-][\p{L}]+)*$", RegexOptions.Compiled, RegexTimeout);
        private static readonly Regex NationalNoRegex = new(@"^(?=.*[A-Za-z])[A-Za-z0-9-]{2,20}$", RegexOptions.Compiled, RegexTimeout);
        private static readonly Regex PhoneCharactersRegex = new(@"^\+?[\d\s\-()]+$", RegexOptions.Compiled, RegexTimeout);
        private static readonly Regex EmailShapeRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", RegexOptions.Compiled, RegexTimeout);

        public static bool IsValidPersonName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return true;

            return NameRegex.IsMatch(value.Trim());
        }

        public static bool IsValidNationalNo(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return NationalNoRegex.IsMatch(value.Trim());
        }

        public static bool IsValidPhone(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string trimmed = value.Trim();
            if (trimmed.Length > MaxPhoneLength)
                return false;

            int digitCount = trimmed.Count(char.IsDigit);
            return PhoneCharactersRegex.IsMatch(trimmed) && digitCount is >= MinPhoneDigits and <= MaxPhoneDigits;
        }

        public static bool IsValidEmail(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return true;

            string trimmed = value.Trim();
            return trimmed.Length <= MaxEmailLength &&
                   EmailShapeRegex.IsMatch(trimmed) &&
                   MailAddress.TryCreate(trimmed, out MailAddress? parsed) &&
                   string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsDateOfBirthInFuture(DateTime dateOfBirth, DateTime? referenceDate = null) =>
            dateOfBirth.Date > (referenceDate ?? DateTime.Today).Date;

        public static bool IsUnderMinimumAge(DateTime dateOfBirth, int minAgeYears = MinCitizenAgeYears, DateTime? referenceDate = null) =>
            dateOfBirth.Date > (referenceDate ?? DateTime.Today).Date.AddYears(-minAgeYears);

        public static bool IsOlderThanMaximumAge(DateTime dateOfBirth, int maxAgeYears = MaxCitizenAgeYears, DateTime? referenceDate = null) =>
            dateOfBirth.Date < (referenceDate ?? DateTime.Today).Date.AddYears(-maxAgeYears);

        public static IRuleBuilderOptions<T, string?> MustBeValidPersonName<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(IsValidPersonName);

        public static IRuleBuilderOptions<T, string?> MustBeValidNationalNo<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(IsValidNationalNo);

        public static IRuleBuilderOptions<T, string?> MustBeValidPhone<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(value => string.IsNullOrWhiteSpace(value) || IsValidPhone(value));

        public static IRuleBuilderOptions<T, string?> MustBeValidEmail<T>(this IRuleBuilder<T, string?> ruleBuilder) =>
            ruleBuilder.Must(IsValidEmail);

        public static IRuleBuilderOptionsConditions<T, DateTime> MustBeValidDateOfBirth<T>(
            this IRuleBuilder<T, DateTime> ruleBuilder,
            int minAgeYears = MinCitizenAgeYears,
            int maxAgeYears = MaxCitizenAgeYears)
        {
            return ruleBuilder.Custom((dateOfBirth, context) =>
            {
                DateTime today = DateTime.Today;
                if (IsDateOfBirthInFuture(dateOfBirth, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        "Date of Birth cannot be in the future.")
                    {
                        ErrorCode = "Person.InvalidDateOfBirth"
                    });
                    return;
                }

                if (IsUnderMinimumAge(dateOfBirth, minAgeYears, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        $"Citizen must be at least {minAgeYears} years old.")
                    {
                        ErrorCode = "Person.UnderAge"
                    });
                    return;
                }

                if (IsOlderThanMaximumAge(dateOfBirth, maxAgeYears, today))
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        $"Date of Birth cannot be more than {maxAgeYears} years ago.")
                    {
                        ErrorCode = "Person.InvalidDateOfBirth"
                    });
                }
            });
        }
    }
}

