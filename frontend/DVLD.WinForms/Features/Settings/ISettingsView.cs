#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Settings
{
    public sealed record OperatorProfileData(
        string FirstName,
        string SecondName,
        string ThirdName,
        string LastName,
        string NationalNo,
        string Phone,
        string Email,
        string City,
        string State,
        string Street);

    public sealed record PasswordChangeInput(
        string CurrentPassword,
        string NewPassword,
        string ConfirmPassword);

    internal sealed class SettingsBannerEventArgs : EventArgs
    {
        public string Title { get; }
        public string Message { get; }
        public HeaderBadgeTone Tone { get; }

        public SettingsBannerEventArgs(string title, string message, HeaderBadgeTone tone)
        {
            Title = title;
            Message = message;
            Tone = tone;
        }

        public static SettingsBannerEventArgs? FromFeedback(
            string message,
            bool isError,
            bool hasGlobalError,
            string errorTitle,
            string progressTitle,
            string successTitle)
        {
            if (string.IsNullOrWhiteSpace(message))
                return null;

            if (isError)
                return hasGlobalError ? null : new SettingsBannerEventArgs(errorTitle, message, HeaderBadgeTone.Danger);

            bool isProgress = message.EndsWith("...", StringComparison.Ordinal);
            return new SettingsBannerEventArgs(
                isProgress ? progressTitle : successTitle,
                message,
                isProgress ? HeaderBadgeTone.Info : HeaderBadgeTone.Success);
        }
    }

    internal static class SettingsSectionErrorBinder
    {
        public static FormErrorComponent Create(
            Control host,
            Label feedbackLabel,
            Action<SettingsBannerEventArgs> raiseBanner,
            Action resetBanner,
            string globalErrorTitle,
            string validationErrorTitle,
            string progressTitle,
            string successTitle,
            string actionVerb = "saving")
        {
            FormErrorComponent errors = new(host, actionVerb);
            return errors
                .UseGlobalErrorHandler(msg => raiseBanner(
                    new SettingsBannerEventArgs(globalErrorTitle, msg, HeaderBadgeTone.Danger)))
                .UseFeedbackLabel(
                    feedbackLabel,
                    onFeedbackShown: (msg, isErr) =>
                    {
                        if (SettingsBannerEventArgs.FromFeedback(
                            msg,
                            isErr,
                            errors.HasGlobalError,
                            validationErrorTitle,
                            progressTitle,
                            successTitle) is { } args)
                        {
                            raiseBanner(args);
                        }
                    },
                    onAllErrorsCleared: resetBanner);
        }
    }

    public interface ISettingsView
    {
        event EventHandler? LoadRequested;
        event EventHandler? SaveProfileRequested;
        event EventHandler? ChangePasswordRequested;
        event EventHandler? ChangePhotoRequested;
        event EventHandler? ProfileInputChanged;
        event EventHandler? PasswordInputChanged;

        IFormErrorDisplay ProfileErrors { get; }
        IFormErrorDisplay PasswordErrors { get; }

        void SetHeaderProfile(string fullName, string roleText, string nationalNo, string initials, byte[]? photo);
        void PopulateProfile(OperatorProfileData profile);
        OperatorProfileData ReadProfileInput();
        PasswordChangeInput ReadPasswordInput();
        void ClearPasswordInputs();
        bool HasPasswordInput();

        void ApplyRolePermissions(bool isAdmin);
        void SetProfileLoading(bool isLoading);
        void SetProfileLoadFailed(string message);
        void SetProfileSaving(bool isSaving);
        void SetPasswordSaving(bool isSaving);
        string? BrowsePhotoFile(string title);
        void ShowSuccess(string message);
        void NotifyPasswordUpdatedAndReturnToSignIn();
    }
}
