#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using Guna.UI2.WinForms;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Settings
{
    public partial class ProfileSettingsControl : UserControl, IValidatableView
    {
        public event EventHandler? SaveRequested;
        public event EventHandler? InputChanged;
        internal event EventHandler<SettingsBannerEventArgs>? BannerChanged;
        public event EventHandler? BannerResetRequested;

        private readonly FormErrorComponent _errors;
        private bool _suppressDirtyEvents;
        private bool _editable = true;
        private bool _isSaving;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        public ProfileSettingsControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Dock = DockStyle.Fill;

            _errors = SettingsSectionErrorBinder.Create(
                    this,
                    _lblFeedback,
                    args => BannerChanged?.Invoke(this, args),
                    () => BannerResetRequested?.Invoke(this, EventArgs.Empty),
                    globalErrorTitle: "Profile Validation Error",
                    validationErrorTitle: "Profile Validation Error",
                    progressTitle: "Saving Operator Profile",
                    successTitle: "Profile Updated")
                .RegisterFields(
                    ("FirstName", _txtFirstName),
                    ("SecondName", _txtSecondName),
                    ("ThirdName", _txtThirdName),
                    ("LastName", _txtLastName),
                    ("NationalNo", _txtNationalNo),
                    ("Phone", _txtPhone),
                    ("Email", _txtEmail),
                    ("City", _txtCity),
                    ("State", _txtState),
                    ("Street", _txtStreet));

            WireEvents();
        }

        private void WireEvents()
        {
            _btnSaveProfile.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);

            Guna2TextBox[] editableFields =
            [
                _txtFirstName, _txtSecondName, _txtThirdName, _txtLastName,
                _txtPhone, _txtEmail, _txtCity, _txtState, _txtStreet
            ];

            foreach (Guna2TextBox tb in editableFields)
            {
                tb.TextChanged += (_, _) =>
                {
                    if (_suppressDirtyEvents || !_editable || _isSaving)
                        return;

                    InputChanged?.Invoke(this, EventArgs.Empty);
                };

                tb.KeyDown += (_, e) =>
                {
                    if (e.KeyCode != Keys.Enter || !_btnSaveProfile.Enabled)
                        return;

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    SaveRequested?.Invoke(this, EventArgs.Empty);
                };
            }
        }

        public void Populate(OperatorProfileData profile)
        {
            ArgumentNullException.ThrowIfNull(profile);

            _suppressDirtyEvents = true;
            using (_errors.SuppressUpdates())
            {
                try
                {
                    _txtFirstName.Text = profile.FirstName;
                    _txtSecondName.Text = profile.SecondName;
                    _txtThirdName.Text = profile.ThirdName;
                    _txtLastName.Text = profile.LastName;
                    _txtNationalNo.Text = profile.NationalNo;
                    _txtPhone.Text = profile.Phone;
                    _txtEmail.Text = profile.Email;
                    _txtCity.Text = profile.City;
                    _txtState.Text = profile.State;
                    _txtStreet.Text = profile.Street;
                }
                finally
                {
                    _suppressDirtyEvents = false;
                }
            }
        }

        public OperatorProfileData ReadInput() =>
            new(
                _txtFirstName.Text,
                _txtSecondName.Text,
                _txtThirdName.Text,
                _txtLastName.Text,
                _txtNationalNo.Text,
                _txtPhone.Text,
                _txtEmail.Text,
                _txtCity.Text,
                _txtState.Text,
                _txtStreet.Text);

        public void SetEditable(bool editable)
        {
            _editable = editable;

            _txtFirstName.Enabled = editable;
            _txtSecondName.Enabled = editable;
            _txtThirdName.Enabled = editable;
            _txtLastName.Enabled = editable;
            _txtPhone.Enabled = editable;
            _txtEmail.Enabled = editable;
            _txtCity.Enabled = editable;
            _txtState.Enabled = editable;
            _txtStreet.Enabled = editable;
            _btnSaveProfile.Enabled = editable;
        }

        public void SetSaving(bool isSaving)
        {
            _isSaving = isSaving;
            _btnSaveProfile.Text = isSaving ? "Saving..." : "Save Profile Changes";
        }

        public void SetActionVisible(bool visible)
        {
            _btnSaveProfile.Visible = visible;
        }
    }
}
