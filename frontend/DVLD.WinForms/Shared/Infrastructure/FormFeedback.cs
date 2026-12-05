#nullable enable
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Notifications;
using DVLD.WinForms.Shared.Validation;
using System;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public sealed class FormFeedback : IFormFeedback
    {
        private readonly IValidationService _validation;
        private readonly INotificationService _notifications;

        public FormFeedback(IValidationService validation, INotificationService notifications)
        {
            _validation = validation ?? throw new ArgumentNullException(nameof(validation));
            _notifications = notifications ?? throw new ArgumentNullException(nameof(notifications));
        }

        public bool Validate<TModel>(TModel model, IFormErrorDisplay errorDisplay, bool clearErrors = true)
        {
            ArgumentNullException.ThrowIfNull(errorDisplay);

            if (clearErrors)
                errorDisplay.ClearErrors();

            FormErrorSet errors = _validation.Validate(model);
            if (!errors.HasErrors)
                return true;

            errorDisplay.ApplyErrors(errors);

            if (!errorDisplay.HasGlobalErrorDisplay && errors.GlobalErrors.Count > 0)
                _notifications.ShowError(string.Join(" • ", errors.GlobalErrors));

            return false;
        }

        public bool Validate<TModel>(TModel model, out string errorMessage)
        {
            FormErrorSet errors = _validation.Validate(model);
            if (!errors.HasErrors)
            {
                errorMessage = string.Empty;
                return true;
            }

            errorMessage = errors.PrimaryMessage ?? errors.FallbackMessage;
            return false;
        }

        public void ShowApiError(
            ApiResponse response,
            IFormErrorDisplay errorDisplay,
            string fallbackError,
            string? networkError = null)
        {
            ArgumentNullException.ThrowIfNull(response);
            ArgumentNullException.ThrowIfNull(errorDisplay);

            if (response.IsCancelled)
                return;

            if (response.IsNetworkError)
            {
                string message = networkError ?? "Unable to reach the server. Please check your connection.";
                if (errorDisplay.HasGlobalErrorDisplay)
                    errorDisplay.ShowGlobalError(message);
                else
                    _notifications.ShowError(message);
                return;
            }

            FormErrorSet apiErrors = ApiErrorMapper.Map(response.Error, fallbackError);
            errorDisplay.ApplyErrors(apiErrors);

            if (!errorDisplay.HasGlobalErrorDisplay)
            {
                if (apiErrors.GlobalErrors.Count > 0)
                    _notifications.ShowError(string.Join(" • ", apiErrors.GlobalErrors));
                else if (apiErrors.FieldErrors.Count == 0)
                    _notifications.ShowError(response.GetErrorMessage(fallbackError));
            }
        }
    }
}
