#nullable enable
namespace DVLD.WinForms.Shared.Validation
{
    public static class ValidationErrors
    {
        public static class Person
        {
            public static readonly ValidationError FirstNameRequired =
                new("Person.FirstNameRequired", "First Name is required.", "FirstName");
            public static readonly ValidationError FirstNameInvalidLength =
                new("Person.FirstNameInvalidLength", "First Name must be between 2 and 20 characters.", "FirstName");
            public static readonly ValidationError FirstNameInvalidFormat =
                new("Person.FirstNameInvalidFormat", "First Name may only contain letters, spaces, hyphens, or apostrophes.", "FirstName");

            public static readonly ValidationError SecondNameTooLong =
                new("Person.SecondNameTooLong", "Second Name cannot exceed 20 characters.", "SecondName");
            public static readonly ValidationError SecondNameInvalidFormat =
                new("Person.SecondNameInvalidFormat", "Second Name may only contain letters, spaces, hyphens, or apostrophes.", "SecondName");

            public static readonly ValidationError ThirdNameTooLong =
                new("Person.ThirdNameTooLong", "Third Name cannot exceed 20 characters.", "ThirdName");
            public static readonly ValidationError ThirdNameInvalidFormat =
                new("Person.ThirdNameInvalidFormat", "Third Name may only contain letters, spaces, hyphens, or apostrophes.", "ThirdName");

            public static readonly ValidationError LastNameRequired =
                new("Person.LastNameRequired", "Last Name is required.", "LastName");
            public static readonly ValidationError LastNameInvalidLength =
                new("Person.LastNameInvalidLength", "Last Name must be between 2 and 20 characters.", "LastName");
            public static readonly ValidationError LastNameInvalidFormat =
                new("Person.LastNameInvalidFormat", "Last Name may only contain letters, spaces, hyphens, or apostrophes.", "LastName");

            public static readonly ValidationError NationalNoRequired =
                new("Person.NationalNoRequired", "National No is required.", "NationalNo");
            public static readonly ValidationError NationalNoInvalidFormat =
                new("Person.NationalNoInvalidFormat", "National No must be 2-20 characters (letters, numbers, or hyphens).", "NationalNo");

            public static readonly ValidationError DateOfBirthInFuture =
                new("Person.DateOfBirthInFuture", "Date of Birth cannot be in the future.", "DateOfBirth");
            public static readonly ValidationError UnderAge =
                new("Person.UnderAge", "Citizen must be at least 18 years old.", "DateOfBirth");
            public static readonly ValidationError DateOfBirthTooOld =
                new("Person.DateOfBirthTooOld", "Date of Birth cannot be more than 120 years ago.", "DateOfBirth");

            public static readonly ValidationError InvalidGender =
                new("Person.InvalidGender", "Please select a valid gender.", "Gender");

            public static readonly ValidationError PhoneRequired =
                new("Person.PhoneRequired", "Phone number is required.", "Phone");
            public static readonly ValidationError InvalidPhone =
                new("Person.InvalidPhone", "Phone number must contain 7 to 15 digits (optional +, spaces, dashes, or parentheses).", "Phone");

            public static readonly ValidationError EmailRequired =
                new("Person.EmailRequired", "Email address is required.", "Email");
            public static readonly ValidationError InvalidEmail =
                new("Person.InvalidEmail", "Please enter a valid email address (e.g., name@example.com).", "Email");

            public static readonly ValidationError CityRequired =
                new("Person.CityRequired", "City is required.", "City");
            public static readonly ValidationError CityTooLong =
                new("Person.CityTooLong", "City cannot exceed 100 characters.", "City");
            public static readonly ValidationError StateRequired =
                new("Person.StateRequired", "State / Province is required.", "State");
            public static readonly ValidationError StateTooLong =
                new("Person.StateTooLong", "State / Province cannot exceed 100 characters.", "State");
            public static readonly ValidationError StreetRequired =
                new("Person.StreetRequired", "Street address is required.", "Street");
            public static readonly ValidationError StreetTooLong =
                new("Person.StreetTooLong", "Street address cannot exceed 100 characters.", "Street");

            public static readonly ValidationError LinkedPersonRequired =
                new("Person.LinkedPersonRequired", "Link a valid citizen record using Find Citizen first.", "PersonId");
        }

        public static class User
        {
            public static readonly ValidationError UsernameRequired =
                new("User.UsernameRequired", "Username is required.", "Username");
            public static readonly ValidationError UsernameTooLong =
                new("User.UsernameTooLong", "Username cannot exceed 20 characters.", "Username");
            public static readonly ValidationError PasswordRequired =
                new("User.PasswordRequired", "Password is required.", "Password");
            public static readonly ValidationError CurrentPasswordRequired =
                new("User.CurrentPasswordRequired", "Your current password is required.", "CurrentPassword");
            public static readonly ValidationError PasswordTooShort =
                new("User.PasswordTooShort", "Password must be at least 6 characters long.", "Password");
            public static readonly ValidationError ConfirmPasswordRequired =
                new("User.ConfirmPasswordRequired", "Please confirm your password.", "ConfirmPassword");
            public static readonly ValidationError PasswordConfirmationMismatch =
                new("User.PasswordConfirmationMismatch", "New password and confirmation do not match.", "ConfirmPassword");
            public static readonly ValidationError AllPasswordFieldsRequired =
                new("User.AllPasswordFieldsRequired", "Please fill in all password fields.", "Password");
        }

        public static class Auth
        {
            public static readonly ValidationError CredentialsRequired =
                new("Auth.CredentialsRequired", "Please enter both username and password.");
            public static readonly ValidationError UsernameRequired =
                new("Auth.UsernameRequired", "Username is required.", "Username");
            public static readonly ValidationError PasswordRequired =
                new("Auth.PasswordRequired", "Password is required.", "Password");
        }

        public static class Photo
        {
            public static readonly ValidationError UnreadableOrEmpty =
                new("Photo.UnreadableOrEmpty", "Selected image file could not be read.", "Photo");
            public static readonly ValidationError UnsupportedFormat =
                new("Photo.UnsupportedFormat", "Unsupported image format. Please choose a PNG, JPG, WEBP, or BMP file.", "Photo");
            public static readonly ValidationError FileTooLarge =
                new("Photo.FileTooLarge", "Selected image exceeds the 2 MB maximum size.", "Photo");
            public static readonly ValidationError InvalidImageContent =
                new("Photo.InvalidImageContent", "Selected file is not a valid image.", "Photo");
        }

        public static class Fees
        {
            public static readonly ValidationError TitleRequired =
                new("Fees.TitleRequired", "Display title cannot be empty.", "Title");
            public static readonly ValidationError InvalidAmount =
                new("Fees.InvalidAmount", "Enter a valid non-negative decimal amount (for example 15.00).", "Amount");
        }

        public static class Detain
        {
            public static readonly ValidationError FineAmountInvalid =
                new("Detain.FineAmountInvalid", "Enter a valid numeric fine amount before detaining this licence.", "FineFees");
            public static readonly ValidationError FineAmountNonPositive =
                new("Detain.FineAmountNonPositive", "Fine amount must be greater than zero.", "FineFees");
        }

        public static class Common
        {
            public static ValidationError Required(string fieldName, string? fieldKey = null) =>
                new("Common.Required", $"{fieldName} is required.", fieldKey);

            public static ValidationError MaxLength(string fieldName, int maxLength, string? fieldKey = null) =>
                new("Common.MaxLength", $"{fieldName} cannot exceed {maxLength} characters.", fieldKey);

            public static ValidationError InvalidId(string entityName, string? fieldKey = null) =>
                new("Common.InvalidId", $"Please select a valid {entityName}.", fieldKey);
        }
    }
}
