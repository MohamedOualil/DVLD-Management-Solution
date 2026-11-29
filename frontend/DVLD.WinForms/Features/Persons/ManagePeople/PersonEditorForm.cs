#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public partial class PersonEditorForm : Form, IPersonEditorView
    {
        private const string DefaultFooterHint = "Fields marked with * are required to save a citizen record.";

        private readonly FormErrorComponent _errors;

        public event EventHandler? LoadRequested;
        public event EventHandler? SaveRequested;
        public event EventHandler? CancelRequested;
        public event EventHandler? SelectPhotoRequested;
        public event EventHandler? RemovePhotoRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        public PersonEditorForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            cmbGender.SelectedIndex = 0;
            dtpDateOfBirth.MaxDate = DateTime.Today;

            _errors = new FormErrorComponent(this)
                .UseGlobalErrorPanel(pnlGlobalError, lblGlobalErrorText, globalErrorToolTip)
                .UseFooter(pageActionFooter, () => DefaultFooterHint)
                .RegisterFields(
                    (nameof(PersonEditorData.FirstName), txtFirstName),
                    (nameof(PersonEditorData.SecondName), txtSecondName),
                    (nameof(PersonEditorData.ThirdName), txtThirdName),
                    (nameof(PersonEditorData.LastName), txtLastName),
                    (nameof(PersonEditorData.NationalNo), txtNationalNo),
                    (nameof(PersonEditorData.DateOfBirth), dtpDateOfBirth),
                    (nameof(PersonEditorData.Gender), cmbGender),
                    (nameof(PersonEditorData.Phone), txtPhone),
                    (nameof(PersonEditorData.Email), txtEmail),
                    (nameof(PersonEditorData.City), txtCity),
                    (nameof(PersonEditorData.Street), txtStreet))
                .RegisterField("Photo", photoFrame, lblPhotoError);

            Load += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
            Shown += (_, _) =>
            {
                if (txtFirstName.CanFocus)
                    txtFirstName.Focus();
            };
            FormClosed += (_, _) => PersonPhotoHelper.Clear(pbPhoto, fallbackImage: null);

            pageHeader.BackRequested += (_, _) => CancelRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => CancelRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            btnSelectPhoto.Click += (_, _) => SelectPhotoRequested?.Invoke(this, EventArgs.Empty);
            btnRemovePhoto.Click += (_, _) => RemovePhotoRequested?.Invoke(this, EventArgs.Empty);

            ModalDialogShellHelper.Attach(
                this,
                borderRadius: 13f,
                onEscape: () => CancelRequested?.Invoke(this, EventArgs.Empty),
                topAccentBar,
                pageHeader,
                formCard,
                pageActionFooter);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                SaveRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void Populate(PersonEditorData data)
        {
            ArgumentNullException.ThrowIfNull(data);

            using (_errors.SuppressUpdates())
            {
                txtFirstName.Text = data.FirstName ?? string.Empty;
                txtSecondName.Text = data.SecondName ?? string.Empty;
                txtThirdName.Text = data.ThirdName ?? string.Empty;
                txtLastName.Text = data.LastName ?? string.Empty;
                txtNationalNo.Text = data.NationalNo ?? string.Empty;
                txtPhone.Text = data.Phone ?? string.Empty;
                txtEmail.Text = data.Email ?? string.Empty;
                txtCity.Text = data.City ?? string.Empty;
                txtStreet.Text = data.Street ?? string.Empty;
                cmbGender.SelectedIndex = data.Gender == Gender.Female ? 1 : 0;

                if (data.DateOfBirth != default)
                {
                    if (data.DateOfBirth < dtpDateOfBirth.MinDate)
                        dtpDateOfBirth.MinDate = data.DateOfBirth.Date;
                    if (data.DateOfBirth > dtpDateOfBirth.MaxDate)
                        dtpDateOfBirth.MaxDate = data.DateOfBirth.Date;
                    dtpDateOfBirth.Value = data.DateOfBirth;
                }
            }
        }

        public PersonEditorData ReadFormData() => new(
            txtFirstName.Text,
            txtSecondName.Text,
            txtThirdName.Text,
            txtLastName.Text,
            txtNationalNo.Text,
            dtpDateOfBirth.Value.Date,
            cmbGender.SelectedIndex == 1 ? Gender.Female : Gender.Male,
            txtPhone.Text,
            txtEmail.Text,
            txtCity.Text,
            txtStreet.Text);

        public void SetCreateMode()
        {
            formCard.Enabled = true;
            pageHeader.Configure(
                "Register New Person",
                "Enter citizen identity, contact, and address details",
                "● New Person",
                HeaderBadgeTone.Info,
                showBackButton: true,
                iconText: "PR");

            txtNationalNo.Enabled = true;
            pageActionFooter.SetState(true, DefaultFooterHint);
        }

        public void SetEditMode(int personId, string? nationalNo = null)
        {
            string subtitle = string.IsNullOrWhiteSpace(nationalNo)
                ? "Loading citizen profile..."
                : $"Editing profile for {nationalNo}";

            pageHeader.Configure(
                $"Update Person #{personId}",
                subtitle,
                "● Edit Mode",
                HeaderBadgeTone.Warning,
                showBackButton: true,
                iconText: "PR");

            txtNationalNo.Enabled = false;
            if (!string.IsNullOrWhiteSpace(nationalNo))
                pageActionFooter.SetState(true, DefaultFooterHint);
        }

        public string? BrowsePhotoFile(string title) =>
            PersonPhotoHelper.BrowsePhotoFile(this, title);

        public void DisplayPhoto(byte[]? photoBytes)
        {
            if (photoBytes is { Length: > 0 })
                PersonPhotoHelper.LoadFromBytes(pbPhoto, photoBytes);
            else
                PersonPhotoHelper.Clear(pbPhoto);
        }

        public void SetRemovePhotoVisible(bool visible)
        {
            btnRemovePhoto.Visible = visible;
        }

        public void SetLoading(bool isLoading)
        {
            formCard.Enabled = !isLoading;
            pageActionFooter.SetBusy(isLoading, "Loading...");
            if (isLoading)
            {
                pageActionFooter.SecondaryButtonEnabled = true;
                pageActionFooter.SetState(false, "Loading citizen profile...", isWarningOrError: false);
            }
            else
            {
                pageActionFooter.PrimaryButtonEnabled = true;
            }
        }

        public void SetLoadFailed(string message)
        {
            pageActionFooter.SetBusy(false);
            formCard.Enabled = false;
            _errors.ShowGlobalError(message);
            pageActionFooter.SetState(false, message, isWarningOrError: true);
        }

        public void SetSaving(bool isSaving)
        {
            formCard.Enabled = !isSaving;
            pageHeader.Enabled = !isSaving;
            pageActionFooter.SetBusy(isSaving, "Saving...");
            if (!isSaving)
                pageActionFooter.PrimaryButtonEnabled = true;

            btnSelectPhoto.Enabled = !isSaving;
            btnRemovePhoto.Enabled = !isSaving;
        }

        public void CloseWithSuccess()
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        public void CloseWithCancel()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
