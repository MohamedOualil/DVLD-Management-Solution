#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Administration.Users
{
    public partial class UserEditorForm : Form, IUserEditorView
    {
        private readonly FormErrorComponent _errors;
        private UserEditorMode _mode = UserEditorMode.Create;
        private bool _isSelfPasswordChange;
        private bool _isSelfEdit;
        private bool _isSubmitting;

        public event EventHandler? LoadRequested;
        public event EventHandler? SaveRequested;
        public event EventHandler? CancelRequested;
        public event EventHandler? LookupPersonRequested;
        public event EventHandler? LookupInputChanged;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        public UserEditorForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            txtUsername.MaxLength = 50;
            txtCurrentPassword.MaxLength = 100;
            txtPassword.MaxLength = 100;
            txtConfirmPassword.MaxLength = 100;

            cmbRole.Items.AddRange(new object[] { "Employee", "Admin" });
            cmbRole.SelectedIndex = 0;

            _errors = new FormErrorComponent(this)
                .UseStatusBanner(statusBanner, "Save Rejected")
                .UseFooter(pageActionFooter, GetDefaultFooterHint)
                .RegisterField("PersonId", txtPersonLookup)
                .RegisterField("Username", txtUsername)
                .RegisterField("CurrentPassword", txtCurrentPassword)
                .RegisterField("Password", txtPassword, aliases: "NewPassword")
                .RegisterField("ConfirmPassword", txtConfirmPassword);

            Load += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);

            btnFindPerson.Click += (_, _) => LookupPersonRequested?.Invoke(this, EventArgs.Empty);
            txtPersonLookup.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LookupPersonRequested?.Invoke(this, EventArgs.Empty);
                }
            };
            txtPersonLookup.TextChanged += (_, _) => LookupInputChanged?.Invoke(this, EventArgs.Empty);

            KeyEventHandler submitOnEnter = (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && !_isSubmitting)
                {
                    e.SuppressKeyPress = true;
                    SaveRequested?.Invoke(this, EventArgs.Empty);
                }
            };
            txtUsername.KeyDown += submitOnEnter;
            txtCurrentPassword.KeyDown += submitOnEnter;
            txtPassword.KeyDown += submitOnEnter;
            txtConfirmPassword.KeyDown += submitOnEnter;

            pageHeader.BackRequested += (_, _) => CancelRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => CancelRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);

            ModalDialogShellHelper.Attach(
                this,
                borderRadius: 13f,
                onEscape: () => CancelRequested?.Invoke(this, EventArgs.Empty),
                topAccentBar,
                pageHeader,
                statusBanner,
                formCard,
                pageActionFooter);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PersonLookupQuery => txtPersonLookup.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UsernameInput => txtUsername.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Role SelectedRole => cmbRole.SelectedIndex == 1 ? Role.Admin : Role.Employee;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsActiveInput => chkIsActive.Checked;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CurrentPasswordInput => txtCurrentPassword.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PasswordInput => txtPassword.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ConfirmPasswordInput => txtConfirmPassword.Text;

        private string GetDefaultFooterHint() => _mode switch
        {
            UserEditorMode.Create => "Link a citizen record and complete all required fields.",
            UserEditorMode.EditRoleAndStatus => "Adjust role or active login status, then click Save Role & Status.",
            _ when _isSelfPasswordChange => "Enter your current password and new password, then click Update Password.",
            _ => "Enter and confirm the new password, then click Update Password."
        };

        public void SetCreateMode()
        {
            using (_errors.SuppressUpdates())
            {
                _mode = UserEditorMode.Create;
                _isSelfPasswordChange = false;
                _isSelfEdit = false;

                pageHeader.Configure(
                    "Create Employee User",
                    "Link an existing citizen record to a system employee or administrator login",
                    "● New Account",
                    HeaderBadgeTone.Info,
                    showBackButton: true,
                    iconText: "US");

                statusBanner.SetBanner(
                    "Step 1: Link Citizen Profile",
                    "Find the citizen by Person ID or National No, then set their username, role, and initial password.",
                    HeaderBadgeTone.Info);

                txtPersonLookup.Clear();
                txtPersonLookup.Enabled = true;
                btnFindPerson.Enabled = true;
                ClearLinkedPerson();

                txtUsername.Clear();
                txtUsername.Enabled = true;
                cmbRole.Enabled = true;
                cmbRole.SelectedIndex = 0;
                chkIsActive.Enabled = true;
                chkIsActive.Checked = true;

                lblCurrentPassword.Visible = false;
                txtCurrentPassword.Visible = false;
                txtCurrentPassword.Clear();

                lblPassword.Text = "INITIAL PASSWORD *";
                lblPassword.Location = new Point(20, 174);
                txtPassword.Location = new Point(20, 192);
                lblConfirmPassword.Location = new Point(332, 174);
                txtConfirmPassword.Location = new Point(332, 192);

                lblPassword.Visible = true;
                txtPassword.Visible = true;
                txtPassword.Clear();
                lblConfirmPassword.Visible = true;
                txtConfirmPassword.Visible = true;
                txtConfirmPassword.Clear();

                pageActionFooter.PrimaryButtonText = "Create User";
                pageActionFooter.SetState(true, "Link a citizen record and complete all required fields.");
            }
        }

        public void SetEditMode(UserResponse user, bool isSelf)
        {
            ArgumentNullException.ThrowIfNull(user);

            using (_errors.SuppressUpdates())
            {
                _mode = UserEditorMode.EditRoleAndStatus;
                _isSelfPasswordChange = false;
                _isSelfEdit = isSelf;

                pageHeader.Configure(
                    $"Manage User #{user.UserId}",
                    $"Updating role permissions and access status for @{user.UserName}",
                    user.IsActive ? "● Active" : "● Inactive",
                    user.IsActive ? HeaderBadgeTone.Success : HeaderBadgeTone.Warning,
                    showBackButton: true,
                    iconText: "US");

                if (isSelf)
                {
                    statusBanner.SetBanner(
                        $"Managing Own Account (@{user.UserName})",
                        "You cannot demote or deactivate your own currently signed-in administrator account.",
                        HeaderBadgeTone.Warning);
                }
                else
                {
                    statusBanner.SetBanner(
                        $"Editing @{user.UserName}",
                        "Admins can promote/demote Employee and Admin roles or activate/deactivate sign-in access.",
                        HeaderBadgeTone.Info);
                }

                txtPersonLookup.Text = user.PersonId.ToString();
                txtPersonLookup.Enabled = false;
                btnFindPerson.Enabled = false;
                lblPersonName.Text = string.IsNullOrWhiteSpace(user.FullName) ? $"Person #{user.PersonId}" : user.FullName;
                lblPersonMeta.Text = $"Linked Person ID #{user.PersonId}  •  User ID #{user.UserId}";
                ApplyPersonBoxTone(linked: true);

                txtUsername.Text = user.UserName;
                txtUsername.Enabled = false;
                cmbRole.SelectedIndex = user.Role == Role.Admin ? 1 : 0;
                cmbRole.Enabled = !isSelf;
                chkIsActive.Checked = user.IsActive;
                chkIsActive.Enabled = !isSelf;

                lblCurrentPassword.Visible = false;
                txtCurrentPassword.Visible = false;
                lblPassword.Visible = false;
                txtPassword.Visible = false;
                lblConfirmPassword.Visible = false;
                txtConfirmPassword.Visible = false;

                pageActionFooter.PrimaryButtonText = "Save Role & Status";
                pageActionFooter.SetState(
                    !isSelf,
                    isSelf
                        ? "Self role/status changes must be performed by another administrator."
                        : "Adjust role or active login status, then click Save Role & Status.",
                    isWarningOrError: isSelf);
            }
        }

        public void SetChangePasswordMode(UserResponse user, bool isSelf)
        {
            ArgumentNullException.ThrowIfNull(user);

            using (_errors.SuppressUpdates())
            {
                _mode = UserEditorMode.ChangePassword;
                _isSelfPasswordChange = isSelf;
                _isSelfEdit = isSelf;

                if (isSelf)
                {
                    pageHeader.Configure(
                        $"Change Password — @{user.UserName}",
                        $"Update your administrator password for User #{user.UserId} ({user.FullName})",
                        "● Security",
                        HeaderBadgeTone.Warning,
                        showBackButton: true,
                        iconText: "PW");

                    statusBanner.SetBanner(
                        "Verify Current Password",
                        "Enter your current password before setting a new password (at least 6 characters).",
                        HeaderBadgeTone.Warning);

                    lblCurrentPassword.Text = "CURRENT PASSWORD *";
                    txtCurrentPassword.PlaceholderText = "Enter your current password";
                }
                else
                {
                    pageHeader.Configure(
                        $"Reset Password — @{user.UserName}",
                        $"Overwrite password for User #{user.UserId} ({user.FullName})",
                        "● Security",
                        HeaderBadgeTone.Warning,
                        showBackButton: true,
                        iconText: "PW");

                    statusBanner.SetBanner(
                        "Admin Password Reset",
                        "Enter a new password (at least 6 characters) to overwrite this user's password. Existing passwords cannot be viewed.",
                        HeaderBadgeTone.Warning);
                }

                txtPersonLookup.Text = user.PersonId.ToString();
                txtPersonLookup.Enabled = false;
                btnFindPerson.Enabled = false;
                lblPersonName.Text = string.IsNullOrWhiteSpace(user.FullName) ? $"Person #{user.PersonId}" : user.FullName;
                lblPersonMeta.Text = $"@{user.UserName}  •  Role: {user.Role}";
                ApplyPersonBoxTone(linked: true);

                txtUsername.Text = user.UserName;
                txtUsername.Enabled = false;
                cmbRole.SelectedIndex = user.Role == Role.Admin ? 1 : 0;
                cmbRole.Enabled = false;
                chkIsActive.Checked = user.IsActive;
                chkIsActive.Enabled = false;

                lblCurrentPassword.Visible = isSelf;
                txtCurrentPassword.Visible = isSelf;
                txtCurrentPassword.Clear();

                int passwordLabelY = isSelf ? 244 : 174;
                int passwordInputY = isSelf ? 262 : 192;

                lblPassword.Text = "NEW PASSWORD *";
                lblPassword.Location = new Point(20, passwordLabelY);
                txtPassword.Location = new Point(20, passwordInputY);
                lblConfirmPassword.Location = new Point(332, passwordLabelY);
                txtConfirmPassword.Location = new Point(332, passwordInputY);

                lblPassword.Visible = true;
                txtPassword.Visible = true;
                txtPassword.Clear();
                lblConfirmPassword.Visible = true;
                txtConfirmPassword.Visible = true;
                txtConfirmPassword.Clear();

                pageActionFooter.PrimaryButtonText = "Update Password";
                pageActionFooter.SetState(
                    true,
                    isSelf
                        ? "Enter your current password and new password, then click Update Password."
                        : "Enter and confirm the new password, then click Update Password.");
            }
        }

        public void SetLookupBusy(bool isBusy)
        {
            btnFindPerson.Enabled = !isBusy && _mode == UserEditorMode.Create && !_isSubmitting;
            btnFindPerson.Text = isBusy ? "Searching…" : "Find Citizen";
        }

        public void DisplayLinkedPerson(int personId, string fullName, string nationalNo)
        {
            lblPersonName.Text = string.IsNullOrWhiteSpace(fullName) ? $"Person #{personId}" : fullName;
            lblPersonMeta.Text = $"Person ID #{personId}  •  National No: {nationalNo}";
            ApplyPersonBoxTone(linked: true);
        }

        public void ClearLinkedPerson()
        {
            lblPersonName.Text = "No citizen linked yet";
            lblPersonMeta.Text = "Enter Person ID or National No and click Find Citizen";
            ApplyPersonBoxTone(linked: false);
        }

        public void SetStatusBanner(string title, string description, HeaderBadgeTone tone)
        {
            statusBanner.SetBanner(title, description, tone);
        }

        private void ApplyPersonBoxTone(bool linked)
        {
            personSummaryBox.FillColor = linked
                ? Color.FromArgb(240, 253, 244)
                : Color.FromArgb(248, 250, 252);
            personSummaryBox.BorderColor = linked
                ? Color.FromArgb(187, 247, 208)
                : Color.FromArgb(226, 232, 240);
        }

        public void SetLoading(bool isLoading)
        {
            formCard.Enabled = !isLoading;
            pageActionFooter.SetBusy(isLoading, "Loading…");
        }

        public void SetLoadFailed(string message)
        {
            formCard.Enabled = false;
            _errors.ShowGlobalError(message);
            _errors.ShowFeedback(message, isError: true);
        }

        public void SetSaving(bool isSaving)
        {
            _isSubmitting = isSaving;
            pageHeader.Enabled = !isSaving;
            pageActionFooter.SetBusy(isSaving, "Saving…");

            if (_mode == UserEditorMode.Create)
            {
                txtPersonLookup.Enabled = !isSaving;
                btnFindPerson.Enabled = !isSaving;
                txtUsername.Enabled = !isSaving;
                cmbRole.Enabled = !isSaving;
                chkIsActive.Enabled = !isSaving;
                txtPassword.Enabled = !isSaving;
                txtConfirmPassword.Enabled = !isSaving;
            }
            else if (_mode == UserEditorMode.EditRoleAndStatus)
            {
                cmbRole.Enabled = !isSaving && !_isSelfEdit;
                chkIsActive.Enabled = !isSaving && !_isSelfEdit;
            }
            else
            {
                txtCurrentPassword.Enabled = !isSaving && _isSelfPasswordChange;
                txtPassword.Enabled = !isSaving;
                txtConfirmPassword.Enabled = !isSaving;
            }
        }

        public void CloseWithSuccess()
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        public void CloseWithCancel()
        {
            if (_isSubmitting)
                return;

            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
