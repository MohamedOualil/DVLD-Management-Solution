#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Validation;
using System;
using System.Globalization;

using DVLD.WinForms.Shared.Validation;

namespace DVLD.WinForms.Shared.Validation.Legacy
{
    public static class InputValidator
    {
        public const int MinCitizenAgeYears = SharedValidationRules.MinCitizenAgeYears;
        public const int MaxCitizenAgeYears = SharedValidationRules.MaxCitizenAgeYears;
        public const int MinPasswordLength = SharedValidationRules.MinPasswordLength;

        public static ValidationResult ValidateRequired(string? value, ValidationError error) =>
            string.IsNullOrWhiteSpace(value)
                ? ValidationResult.Failure(error)
                : ValidationResult.Success();

        public static ValidationResult ValidateMaxLength(string? value, int maxLength, ValidationError error) =>
            !string.IsNullOrWhiteSpace(value) && value.Trim().Length > maxLength
                ? ValidationResult.Failure(error)
                : ValidationResult.Success();

        public static ValidationResult ValidatePositiveId(int id, ValidationError error) =>
            id > 0
                ? ValidationResult.Success()
                : ValidationResult.Failure(error);

        public static ValidationResult ValidateNonNegativeDecimal(string? rawValue, out decimal parsedValue, ValidationError error)
        {
            const NumberStyles strictStyles = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint;
            if (decimal.TryParse(rawValue, strictStyles, CultureInfo.InvariantCulture, out parsedValue) && parsedValue >= 0m)
                return ValidationResult.Success();

            parsedValue = 0m;
            return ValidationResult.Failure(error);
        }

        public static ValidationResult ValidateFirstName(string? value) =>
            ValidatePersonName(
                value,
                required: true,
                ValidationErrors.Person.FirstNameRequired,
                ValidationErrors.Person.FirstNameInvalidLength,
                ValidationErrors.Person.FirstNameInvalidFormat);

        public static ValidationResult ValidateSecondName(string? value) =>
            ValidatePersonName(
                value,
                required: false,
                ValidationErrors.Person.SecondNameTooLong,
                ValidationErrors.Person.SecondNameTooLong,
                ValidationErrors.Person.SecondNameInvalidFormat);

        public static ValidationResult ValidateThirdName(string? value) =>
            ValidatePersonName(
                value,
                required: false,
                ValidationErrors.Person.ThirdNameTooLong,
                ValidationErrors.Person.ThirdNameTooLong,
                ValidationErrors.Person.ThirdNameInvalidFormat);

        public static ValidationResult ValidateLastName(string? value) =>
            ValidatePersonName(
                value,
                required: true,
                ValidationErrors.Person.LastNameRequired,
                ValidationErrors.Person.LastNameInvalidLength,
                ValidationErrors.Person.LastNameInvalidFormat);

        public static ValidationResult ValidateNationalNo(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(ValidationErrors.Person.NationalNoRequired);

            return SharedValidationRules.IsValidNationalNo(value)
                ? ValidationResult.Success()
                : ValidationResult.Failure(ValidationErrors.Person.NationalNoInvalidFormat);
        }

        public static ValidationResult ValidateDateOfBirth(
            DateTime dateOfBirth,
            int minAgeYears = MinCitizenAgeYears,
            int maxAgeYears = MaxCitizenAgeYears)
        {
            if (SharedValidationRules.IsDateOfBirthInFuture(dateOfBirth))
                return ValidationResult.Failure(ValidationErrors.Person.DateOfBirthInFuture);

            if (SharedValidationRules.IsUnderMinimumAge(dateOfBirth, minAgeYears))
            {
                return minAgeYears == MinCitizenAgeYears
                    ? ValidationResult.Failure(ValidationErrors.Person.UnderAge)
                    : ValidationResult.Failure(new ValidationError("Person.UnderAge", $"Citizen must be at least {minAgeYears} years old.", "DateOfBirth"));
            }

            if (SharedValidationRules.IsOlderThanMaximumAge(dateOfBirth, maxAgeYears))
            {
                return maxAgeYears == MaxCitizenAgeYears
                    ? ValidationResult.Failure(ValidationErrors.Person.DateOfBirthTooOld)
                    : ValidationResult.Failure(new ValidationError("Person.DateOfBirthTooOld", $"Date of Birth cannot be more than {maxAgeYears} years ago.", "DateOfBirth"));
            }

            return ValidationResult.Success();
        }

        public static ValidationResult ValidateGender(Gender gender) =>
            Enum.IsDefined(typeof(Gender), gender)
                ? ValidationResult.Success()
                : ValidationResult.Failure(ValidationErrors.Person.InvalidGender);

        public static ValidationResult ValidatePhone(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(ValidationErrors.Person.PhoneRequired);

            return SharedValidationRules.IsValidPhone(value)
                ? ValidationResult.Success()
                : ValidationResult.Failure(ValidationErrors.Person.InvalidPhone);
        }

        public static ValidationResult ValidateEmail(string? value, bool required = false)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return required
                    ? ValidationResult.Failure(ValidationErrors.Person.EmailRequired)
                    : ValidationResult.Success();
            }

            return SharedValidationRules.IsValidEmail(value)
                ? ValidationResult.Success()
                : ValidationResult.Failure(ValidationErrors.Person.InvalidEmail);
        }

        public static ValidationResult ValidateCity(string? value, bool required = false)
        {
            if (required && string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(ValidationErrors.Person.CityRequired);

            return ValidateMaxLength(value, SharedValidationRules.MaxAddressPartLength, ValidationErrors.Person.CityTooLong);
        }

        public static ValidationResult ValidateState(string? value, bool required = false)
        {
            if (required && string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(ValidationErrors.Person.StateRequired);

            return ValidateMaxLength(value, SharedValidationRules.MaxAddressPartLength, ValidationErrors.Person.StateTooLong);
        }

        public static ValidationResult ValidateStreet(string? value, bool required = false)
        {
            if (required && string.IsNullOrWhiteSpace(value))
                return ValidationResult.Failure(ValidationErrors.Person.StreetRequired);

            return ValidateMaxLength(value, SharedValidationRules.MaxAddressPartLength, ValidationErrors.Person.StreetTooLong);
        }

        public static ValidationResult ValidateLoginCredentials(string? username, string? password) =>
            ValidationResult.Combine(
                ValidateRequired(username, ValidationErrors.Auth.UsernameRequired),
                ValidateRequired(password, ValidationErrors.Auth.PasswordRequired));

        public static ValidationResult ValidateUsername(string? username) =>
            ValidationResult.Combine(
                ValidateRequired(username, ValidationErrors.User.UsernameRequired),
                ValidateMaxLength(username, SharedValidationRules.MaxUsernameLength, ValidationErrors.User.UsernameTooLong));

        public static ValidationResult ValidateNewPassword(
            string? newPassword,
            string? confirmPassword,
            string passwordFieldKey = "Password")
        {
            ValidationResult newPassResult;
            if (string.IsNullOrWhiteSpace(newPassword))
                newPassResult = ValidationResult.Failure(ValidationErrors.User.PasswordRequired with { Field = passwordFieldKey });
            else if (newPassword.Length < MinPasswordLength)
                newPassResult = ValidationResult.Failure(ValidationErrors.User.PasswordTooShort with { Field = passwordFieldKey });
            else
                newPassResult = ValidationResult.Success();

            ValidationResult confirmResult;
            if (string.IsNullOrWhiteSpace(confirmPassword))
                confirmResult = ValidationResult.Failure(ValidationErrors.User.ConfirmPasswordRequired);
            else if (!string.IsNullOrEmpty(newPassword) && !string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
                confirmResult = ValidationResult.Failure(ValidationErrors.User.PasswordConfirmationMismatch);
            else
                confirmResult = ValidationResult.Success();

            return ValidationResult.Combine(newPassResult, confirmResult);
        }

        public static ValidationResult ValidatePasswordChange(
            string? currentPassword,
            string? newPassword,
            string? confirmPassword,
            bool requireCurrentPassword = true,
            string newPasswordFieldKey = "Password")
        {
            ValidationResult currentResult = requireCurrentPassword
                ? ValidateRequired(currentPassword, ValidationErrors.User.CurrentPasswordRequired)
                : ValidationResult.Success();

            return ValidationResult.Combine(
                currentResult,
                ValidateNewPassword(newPassword, confirmPassword, newPasswordFieldKey));
        }

        public static ValidationResult ValidateFeeTitle(string? title) =>
            ValidateRequired(title, ValidationErrors.Fees.TitleRequired);

        public static ValidationResult ValidateFeeAmount(string? rawAmount, out decimal parsedFee) =>
            ValidateNonNegativeDecimal(rawAmount, out parsedFee, ValidationErrors.Fees.InvalidAmount);

        private static ValidationResult ValidatePersonName(
            string? rawValue,
            bool required,
            ValidationError requiredError,
            ValidationError lengthError,
            ValidationError formatError)
        {
            string value = (rawValue ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(value))
                return required ? ValidationResult.Failure(requiredError) : ValidationResult.Success();

            int minLength = required ? SharedValidationRules.MinRequiredNameLength : 1;
            if (value.Length < minLength || value.Length > SharedValidationRules.MaxNameLength)
                return ValidationResult.Failure(lengthError);

            return SharedValidationRules.IsValidPersonName(value)
                ? ValidationResult.Success()
                : ValidationResult.Failure(formatError);
        }
    }
}
