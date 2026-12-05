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
    }

    internal static class SettingsSectionErrorBinder
    {
        public static FormErrorComponent Create(
            Control host,
            Action<SettingsBannerEventArgs> raiseBanner,
            string globalErrorTitle)
        {
            return new FormErrorComponent(host)
                .UseGlobalErrorSink(new SettingsBannerGlobalErrorSink(msg => raiseBanner(
                    new SettingsBannerEventArgs(globalErrorTitle, msg, HeaderBadgeTone.Danger))));
        }

        private sealed class SettingsBannerGlobalErrorSink : IGlobalErrorSink
        {
            private readonly Action<string> _show;

            public SettingsBannerGlobalErrorSink(Action<string> show) => _show = show;

            public void Show(string message) => _show(message);

            public void Clear() { }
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
        void SetStatusBanner(string title, string message, HeaderBadgeTone tone);
        string? BrowsePhotoFile(string title);
        void ShowSuccess(string message);
        void NotifyPasswordUpdatedAndReturnToSignIn();
    }
}
