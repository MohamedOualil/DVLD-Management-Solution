#nullable enable
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Auth
{
    public partial class LoginForm : Form, ILoginView
    {
        public event EventHandler<EventArgs>? LoginRequested;
        public event EventHandler? LoadRequested;

        private readonly FormErrorComponent _errors;
        private bool _isLoading;
        private bool _isPasswordVisible;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username
        {
            get => txtUsername.Text.Trim();
            set => txtUsername.Text = value ?? string.Empty;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Password
        {
            get => txtPassword.Text;
            set => txtPassword.Text = value ?? string.Empty;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RememberMe
        {
            get => swRememberMe.Checked;
            set => swRememberMe.Checked = value;
        }

        public LoginForm()
        {
            InitializeComponent();

            _errors = new FormErrorComponent(this)
                .UseGlobalErrorPanel(pnlErrorBanner, lblErrorMessage);

            lblRememberMe.Click += (_, _) =>
            {
                if (!_isLoading)
                    swRememberMe.Checked = !swRememberMe.Checked;
            };
            txtPassword.IconRightClick += (_, _) => TogglePasswordVisibility();
            txtUsername.TextChanged += (_, _) => _errors.ClearGlobalError();
            txtPassword.TextChanged += (_, _) => _errors.ClearGlobalError();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && _isPasswordVisible)
            {
                _isPasswordVisible = false;
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.PasswordChar = '\0';
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadRequested?.Invoke(this, EventArgs.Empty);

            if (!string.IsNullOrWhiteSpace(txtUsername.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text))
                btnLogin.Select();
            else if (!string.IsNullOrWhiteSpace(txtUsername.Text))
                txtPassword.Select();
            else
                txtUsername.Select();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;

            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        public void HideView()
        {
            if (!IsDisposed)
                Hide();
        }

        public void ShowView()
        {
            if (!IsDisposed)
                Show();
        }

        public void CloseView()
        {
            if (!IsDisposed)
                Close();
        }

        public void SetLoading(bool isLoading)
        {
            _isLoading = isLoading;
            if (isLoading)
                _errors.ClearErrors();

            txtUsername.ReadOnly = isLoading;
            txtPassword.ReadOnly = isLoading;
            txtPassword.IconRightCursor = isLoading ? Cursors.Default : Cursors.Hand;
            swRememberMe.Enabled = !isLoading;
            btnLogin.Enabled = !isLoading;
            btnLogin.Text = isLoading ? "Signing in..." : "Sign In";

            prgLoading.Visible = isLoading;
            if (isLoading)
                prgLoading.Start();
            else
                prgLoading.Stop();
        }

        private void TogglePasswordVisibility()
        {
            if (_isLoading)
                return;

            _isPasswordVisible = !_isPasswordVisible;
            txtPassword.UseSystemPasswordChar = !_isPasswordVisible;
            txtPassword.PasswordChar = '\0';
        }

       
    }
}
