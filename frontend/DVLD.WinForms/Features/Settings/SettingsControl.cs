#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using Guna.UI2.WinForms;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Settings
{
    public partial class SettingsControl : UserControl, ISettingsView
    {
        public event EventHandler? LoadRequested;
        public event EventHandler? SaveProfileRequested;
        public event EventHandler? ChangePasswordRequested;
        public event EventHandler? ChangePhotoRequested;
        public event EventHandler? ProfileInputChanged;
        public event EventHandler? PasswordInputChanged;

        private int _activeTabIndex;
        private bool _isAdmin = true;
        private bool _profileLoadFailed;
        private bool _isLoadingProfile;
        private bool _isSavingProfile;
        private bool _isSavingPassword;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay ProfileErrors => _profileSettingsControl.Errors;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay PasswordErrors => _passwordSecurityControl.Errors;

        public SettingsControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Dock = DockStyle.Fill;

            Disposed += (_, _) => PersonPhotoHelper.Clear(_pbAvatar, fallbackImage: null);

            WireEvents();
            SwitchSubTab(0);
        }

        private void WireEvents()
        {
            _btnTabEditProfile.Click += (_, _) => SwitchSubTab(0);
            _btnTabChangePassword.Click += (_, _) => SwitchSubTab(1);
            _btnChangePhoto.Click += (_, _) => ChangePhotoRequested?.Invoke(this, EventArgs.Empty);

            _profileSettingsControl.SaveRequested += (_, e) => SaveProfileRequested?.Invoke(this, e);
            _profileSettingsControl.InputChanged += (_, e) => ProfileInputChanged?.Invoke(this, e);
            _profileSettingsControl.BannerChanged += (_, e) =>
            {
                if (_activeTabIndex == 0)
                    statusBanner.SetBanner(e.Title, e.Message, e.Tone);
            };
            _profileSettingsControl.BannerResetRequested += (_, _) =>
            {
                if (_activeTabIndex == 0 && !_profileLoadFailed && !_isLoadingProfile)
                    ResetDefaultBannerForTab(0);
            };

            _passwordSecurityControl.SaveRequested += (_, e) => ChangePasswordRequested?.Invoke(this, e);
            _passwordSecurityControl.InputChanged += (_, e) => PasswordInputChanged?.Invoke(this, e);
            _passwordSecurityControl.BannerChanged += (_, e) =>
            {
                if (_activeTabIndex == 1)
                    statusBanner.SetBanner(e.Title, e.Message, e.Tone);
            };
            _passwordSecurityControl.BannerResetRequested += (_, _) =>
            {
                if (_activeTabIndex == 1)
                    ResetDefaultBannerForTab(1);
            };
        }

        private void SettingsControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void PopulateProfile(OperatorProfileData profile) =>
            _profileSettingsControl.Populate(profile);

        public OperatorProfileData ReadProfileInput() =>
            _profileSettingsControl.ReadInput();

        public PasswordChangeInput ReadPasswordInput() =>
            _passwordSecurityControl.ReadInput();

        public void ClearPasswordInputs() =>
            _passwordSecurityControl.ClearInputs();

        public bool HasPasswordInput() =>
            _passwordSecurityControl.HasInput();

        public void ApplyRolePermissions(bool isAdmin)
        {
            _isAdmin = isAdmin;

            navTabsTrack.Visible = isAdmin;
            _btnTabEditProfile.Visible = isAdmin;
            _btnTabChangePassword.Visible = isAdmin;
            _btnChangePhoto.Visible = isAdmin;

            _profileSettingsControl.SetActionVisible(isAdmin);
            _passwordSecurityControl.SetActionVisible(isAdmin);
            _passwordSecurityControl.SetEditable(isAdmin);

            if (!isAdmin)
            {
                _profileSettingsControl.Visible = false;
                _passwordSecurityControl.Visible = false;

                statusBanner.SetBanner(
                    "Administrator Access Required",
                    "Account details, settings, and password management are restricted to administrators.",
                    HeaderBadgeTone.Danger);
            }
        }

        public void SwitchSubTab(int tabIndex)
        {
            if (!_isAdmin || _isSavingProfile || _isSavingPassword)
                return;

            _activeTabIndex = Math.Clamp(tabIndex, 0, 1);

            SetTabButtonStyle(_btnTabEditProfile, _activeTabIndex == 0);
            SetTabButtonStyle(_btnTabChangePassword, _activeTabIndex == 1);

            _profileSettingsControl.Visible = _activeTabIndex == 0;
            _passwordSecurityControl.Visible = _activeTabIndex == 1;

            if (_activeTabIndex == 0)
            {
                _profileSettingsControl.BringToFront();
                _profileSettingsControl.Errors.ClearErrors();
                if (!_profileLoadFailed && !_isLoadingProfile)
                    ResetDefaultBannerForTab(0);
            }
            else
            {
                _passwordSecurityControl.BringToFront();
                _passwordSecurityControl.Errors.ClearErrors();
                ResetDefaultBannerForTab(1);
            }
        }

        private void ResetDefaultBannerForTab(int tabIndex)
        {
            if (_activeTabIndex != tabIndex)
                return;

            if (tabIndex == 0)
            {
                statusBanner.SetBanner(
                    "Operator Profile Ready",
                    "Review or update your personal identity details below. Changes sync with your DVLD operator account.",
                    HeaderBadgeTone.Info);
            }
            else
            {
                statusBanner.SetBanner(
                    "Security & Credentials",
                    "Verify your current password before setting a new operator password (minimum 6 characters).",
                    HeaderBadgeTone.Info);
            }
        }

        private static void SetTabButtonStyle(Guna2Button btn, bool active)
        {
            if (active)
            {
                btn.FillColor = UITheme.PrimaryBlue;
                btn.ForeColor = Color.White;
                btn.HoverState.FillColor = UITheme.PrimaryBlueHover;
                btn.HoverState.ForeColor = Color.White;
            }
            else
            {
                btn.FillColor = Color.Transparent;
                btn.ForeColor = UITheme.LabelInk;
                btn.HoverState.FillColor = UITheme.CardSurface;
                btn.HoverState.ForeColor = UITheme.HeadingInk;
            }
        }

        // --- ISettingsView Implementation ---

        public void SetHeaderProfile(string fullName, string roleText, string nationalNo, string initials, byte[]? photo)
        {
            string resolvedName = string.IsNullOrWhiteSpace(fullName) ? "Operator Account" : fullName;
            string resolvedRole = string.IsNullOrWhiteSpace(roleText) ? "User" : roleText;

            _lblProfileName.Text = resolvedName;
            _lblProfileSubtitle.Text = string.IsNullOrWhiteSpace(nationalNo)
                ? resolvedRole
                : $"{resolvedRole}  •  National No: {nationalNo.Trim()}";
            _lblAvatarInitials.Text = string.IsNullOrWhiteSpace(initials) ? "OP" : initials;

            pageHeader.BadgeText = $"● {resolvedRole}";
            pageHeader.BadgeTone = resolvedRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase)
                ? HeaderBadgeTone.Info
                : HeaderBadgeTone.Neutral;

            PersonPhotoHelper.LoadFromBytes(
                _pbAvatar,
                photo,
                fallbackImage: null,
                loaded => _lblAvatarInitials.Visible = !loaded);
        }

        public void SetProfileLoading(bool isLoading)
        {
            _isLoadingProfile = isLoading;
            if (isLoading)
            {
                _profileLoadFailed = false;
                if (_activeTabIndex == 0)
                {
                    statusBanner.SetBanner(
                        "Loading Operator Profile",
                        "Fetching your operator identity and contact details...",
                        HeaderBadgeTone.Info);
                }
            }
            else if (!_profileLoadFailed && _activeTabIndex == 0)
            {
                ResetDefaultBannerForTab(0);
            }

            ApplyProfileInteractionState();
        }

        public void SetProfileLoadFailed(string message)
        {
            _profileLoadFailed = true;
            _isLoadingProfile = false;
            ApplyProfileInteractionState();

            if (_activeTabIndex == 0)
            {
                statusBanner.SetBanner(
                    "Failed to Load Profile",
                    string.IsNullOrWhiteSpace(message)
                        ? "Unable to load your profile record. Editing is disabled until profile details are available."
                        : message,
                    HeaderBadgeTone.Danger);
            }
        }

        public void SetProfileSaving(bool isSaving)
        {
            _isSavingProfile = isSaving;
            _profileSettingsControl.SetSaving(isSaving);
            ApplyProfileInteractionState();
        }

        public void SetPasswordSaving(bool isSaving)
        {
            _isSavingPassword = isSaving;
            _passwordSecurityControl.SetSaving(isSaving);
            _passwordSecurityControl.SetEditable(_isAdmin && !isSaving);
            UpdateTabButtonsState();
        }

        public string? BrowsePhotoFile(string title) =>
            PersonPhotoHelper.BrowsePhotoFile(FindForm(), title);

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);

        public void NotifyPasswordUpdatedAndReturnToSignIn()
        {
            ConfirmDialog.Alert(
                FindForm(),
                "Password Updated",
                "Your password has been updated and active sessions were revoked for security. Please sign in again with your new password.",
                okText: "Return to Sign In",
                tone: ConfirmDialogTone.Info);

            FindForm()?.Close();
        }

        private void ApplyProfileInteractionState()
        {
            bool canEditProfile = _isAdmin && !_isLoadingProfile && !_isSavingProfile && !_profileLoadFailed;

            _profileSettingsControl.SetEditable(canEditProfile);
            _btnChangePhoto.Enabled = canEditProfile;
            UpdateTabButtonsState();
        }

        private void UpdateTabButtonsState()
        {
            bool tabsEnabled = _isAdmin && !_isSavingProfile && !_isSavingPassword;
            _btnTabEditProfile.Enabled = tabsEnabled;
            _btnTabChangePassword.Enabled = tabsEnabled;
        }
    }
}
