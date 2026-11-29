#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Settings
{
    public partial class PasswordSecurityControl : UserControl, IValidatableView
    {
        private const string ShowPasswordTooltip = "Click the eye icon on the right to show or hide your password";
        private const string HidePasswordTooltip = "Password is visible — click the eye icon to hide";

        public event EventHandler? SaveRequested;
        public event EventHandler? InputChanged;
        internal event EventHandler<SettingsBannerEventArgs>? BannerChanged;
        public event EventHandler? BannerResetRequested;

        private readonly FormErrorComponent _errors;
        private readonly ToolTip _toolTip = new()
        {
            AutoPopDelay = 7000,
            InitialDelay = 250,
            ReshowDelay = 100
        };
        private readonly Dictionary<Guna2TextBox, bool> _visibilityStates = new();
        private bool _suppressDirtyEvents;
        private bool _editable = true;
        private bool _isSaving;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        public PasswordSecurityControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Dock = DockStyle.Fill;

            _errors = SettingsSectionErrorBinder.Create(
                    this,
                    _lblFeedback,
                    args => BannerChanged?.Invoke(this, args),
                    () => BannerResetRequested?.Invoke(this, EventArgs.Empty),
                    globalErrorTitle: "Password Update Failed",
                    validationErrorTitle: "Password Validation Error",
                    progressTitle: "Updating Password",
                    successTitle: "Password Updated",
                    actionVerb: "updating password")
                .RegisterField("CurrentPassword", _txtCurrentPassword)
                .RegisterField("NewPassword", _txtNewPassword, aliases: "Password")
                .RegisterField("ConfirmPassword", _txtConfirmPassword);

            Disposed += (_, _) => _toolTip.Dispose();

            WireEvents();
        }

        private void WireEvents()
        {
            _btnUpdatePassword.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);

            Guna2TextBox[] passwordFields =
            [
                _txtCurrentPassword, _txtNewPassword, _txtConfirmPassword
            ];

            foreach (Guna2TextBox tb in passwordFields)
            {
                _visibilityStates[tb] = false;
                _toolTip.SetToolTip(tb, ShowPasswordTooltip);
                tb.IconRightClick += (_, _) => TogglePasswordVisibility(tb);

                tb.TextChanged += (_, _) =>
                {
                    if (_suppressDirtyEvents || _isSaving)
                        return;

                    InputChanged?.Invoke(this, EventArgs.Empty);
                };

                tb.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter || !_btnUpdatePassword.Enabled)
                        return;

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    SaveRequested?.Invoke(this, EventArgs.Empty);
                };
            }

            VisibleChanged += (_, _) =>
            {
                if (!Visible)
                    ResetPasswordVisibility();
            };
        }

        public PasswordChangeInput ReadInput() =>
            new(_txtCurrentPassword.Text, _txtNewPassword.Text, _txtConfirmPassword.Text);

        public void ClearInputs()
        {
            _suppressDirtyEvents = true;
            using (_errors.SuppressUpdates())
            {
                try
                {
                    _txtCurrentPassword.Text = string.Empty;
                    _txtNewPassword.Text = string.Empty;
                    _txtConfirmPassword.Text = string.Empty;
                }
                finally
                {
                    _suppressDirtyEvents = false;
                }
            }

            ResetPasswordVisibility();
        }

        public bool HasInput() =>
            !string.IsNullOrEmpty(_txtCurrentPassword.Text) ||
            !string.IsNullOrEmpty(_txtNewPassword.Text) ||
            !string.IsNullOrEmpty(_txtConfirmPassword.Text);

        public void SetEditable(bool editable)
        {
            _editable = editable;
            ApplyInteractionState();
        }

        public void SetSaving(bool isSaving)
        {
            _isSaving = isSaving;
            _btnUpdatePassword.Text = isSaving ? "Updating..." : "Update Password";
            ApplyInteractionState();
        }

        public void SetActionVisible(bool visible)
        {
            _btnUpdatePassword.Visible = visible;
        }

        private void ApplyInteractionState()
        {
            bool canEdit = _editable && !_isSaving;
            _txtCurrentPassword.Enabled = canEdit;
            _txtNewPassword.Enabled = canEdit;
            _txtConfirmPassword.Enabled = canEdit;
            _btnUpdatePassword.Enabled = canEdit;

            Cursor iconCursor = canEdit ? Cursors.Hand : Cursors.Default;
            _txtCurrentPassword.IconRightCursor = iconCursor;
            _txtNewPassword.IconRightCursor = iconCursor;
            _txtConfirmPassword.IconRightCursor = iconCursor;
        }

        private void TogglePasswordVisibility(Guna2TextBox textBox)
        {
            if (!_editable || _isSaving)
                return;

            bool isVisible = !_visibilityStates.GetValueOrDefault(textBox);
            _visibilityStates[textBox] = isVisible;
            textBox.UseSystemPasswordChar = !isVisible;
            textBox.PasswordChar = '\0';
            _toolTip.SetToolTip(textBox, isVisible ? HidePasswordTooltip : ShowPasswordTooltip);
        }

        private void ResetPasswordVisibility()
        {
            foreach (Guna2TextBox tb in _visibilityStates.Keys)
            {
                _visibilityStates[tb] = false;
                tb.UseSystemPasswordChar = true;
                tb.PasswordChar = '\0';
                _toolTip.SetToolTip(tb, ShowPasswordTooltip);
            }
        }
    }
}
