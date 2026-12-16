#nullable enable
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Controls;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication
{
    public partial class NewLocalDrivingLicenseControl : UserControl, INewLocalDrivingLicenseView
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsNextStepEnabled
        {
            set
            {
                _canContinue = value;
                ApplyButtonState();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedLicenseClassName => _applicationInfoControl?.SelectedLicenseClassName ?? string.Empty;

        public event EventHandler? NextStepRequested;
        public event EventHandler? GoBackRequested;
        public event EventHandler<int>? LicenseClassSelected;

        private ApplicationWizardStep _step = ApplicationWizardStep.PersonInfoStep;
        private bool _isLoading;
        private bool _canContinue;
        private Control? _personSelectorControl;
        private ApplicationInfoControl? _applicationInfoControl;

        private static readonly SolidBrush SuccessCardAccentBrush = new(Color.FromArgb(16, 185, 129));
        private static readonly SolidBrush SuccessBadgeFillBrush = new(Color.FromArgb(220, 252, 231));
        private static readonly Pen SuccessBadgeBorderPen = new(Color.FromArgb(187, 247, 208), 1.5f);
        private static readonly Pen SuccessBadgeCheckPen = new(Color.FromArgb(21, 128, 61), 2.6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };

        public NewLocalDrivingLicenseControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            guna2Button1.Enabled = false;
            guna2Button2.Enabled = false;
            guna2Button3.Enabled = false;

            footerPanel.SizeChanged += (_, _) => PositionFooterControls();
            successPanel.SizeChanged += (_, _) => CenterSuccessCard();
            successIconBadge.Paint += PaintSuccessBadge;
            successCard.Paint += PaintSuccessCardAccent;
            CenterSuccessCard();
            UpdateStepState(ApplicationWizardStep.PersonInfoStep);
            Disposed += (_, _) => DisposeApplicationInfo();
        }

        private void NextStepButton_Click(object? sender, EventArgs e)
        {
            if (!_isLoading && _canContinue)
                NextStepRequested?.Invoke(this, EventArgs.Empty);
        }

        public void ShowError(string message)
        {
            lblMessage.Text = message;
            lblMessage.Visible = !string.IsNullOrWhiteSpace(message);
        }

        public void ClearErrors()
        {
            lblMessage.Text = string.Empty;
            lblMessage.Visible = false;
        }

        public void UpdateStepState(ApplicationWizardStep stepState)
        {
            _step = stepState;

            bool created = stepState == ApplicationWizardStep.CreateApplication;

            BackButton.Visible = true;
            BackButton.Text = stepState switch
            {
                ApplicationWizardStep.PersonInfoStep => "Cancel",
                ApplicationWizardStep.ApplicantInfoStep => "Back",
                ApplicationWizardStep.CreateApplication => "New Application",
                _ => "Back"
            };
            BackButton.Width = created ? 148 : 116;

            ApplicationPanel.Visible = !created;
            successPanel.Visible = created;
            if (created)
                CenterSuccessCard();

            UpdateStepIndicators();
            ApplyButtonState();
            PositionFooterControls();
        }

        public void ShowPersonSelector(object personSelectorView)
        {
            if (personSelectorView is not Control control)
            {
                throw new ArgumentException(
                    "The person selector view must be a WinForms control.",
                    nameof(personSelectorView));
            }

            ApplicationPanel.SuspendLayout();

            try
            {
                DisposeApplicationInfo();

                if (!ApplicationPanel.Controls.Contains(control))
                {
                    control.Dock = DockStyle.Fill;
                    ApplicationPanel.Controls.Add(control);
                }

                _personSelectorControl = control;
                control.Visible = true;
                control.BringToFront();
            }
            finally
            {
                ApplicationPanel.ResumeLayout(true);
            }
        }

        public void ShowApplicantInfo(ApplicantSummaryRespond applicant, string createdBy)
        {
            ArgumentNullException.ThrowIfNull(applicant);

            var applicationInfo = new ApplicationInfoControl();
            try
            {
                applicationInfo.LoadApplicantData(applicant, createdBy);
                applicationInfo.LicenseClassSelected += OnApplicationInfoLicenseClassSelected;
                applicationInfo.Dock = DockStyle.Fill;
            }
            catch
            {
                applicationInfo.LicenseClassSelected -= OnApplicationInfoLicenseClassSelected;
                applicationInfo.Dispose();
                throw;
            }

            ApplicationPanel.SuspendLayout();
            try
            {
                if (_personSelectorControl is not null)
                    _personSelectorControl.Visible = false;

                DisposeApplicationInfo();
                _applicationInfoControl = applicationInfo;
                ApplicationPanel.Controls.Add(applicationInfo);
                applicationInfo.BringToFront();
            }
            finally
            {
                ApplicationPanel.ResumeLayout(true);
            }
        }

        private void OnApplicationInfoLicenseClassSelected(object? sender, int classId)
        {
            LicenseClassSelected?.Invoke(this, classId);
        }

        private void DisposeApplicationInfo()
        {
            if (_applicationInfoControl is null)
                return;

            _applicationInfoControl.LicenseClassSelected -= OnApplicationInfoLicenseClassSelected;
            ApplicationPanel.Controls.Remove(_applicationInfoControl);
            _applicationInfoControl.Dispose();
            _applicationInfoControl = null;
        }

        private void BackButton_Click(object? sender, EventArgs e)
        {
            if (!_isLoading)
                GoBackRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetLoading(bool isLoading)
        {
            _isLoading = isLoading;

            ApplicationPanel.Enabled = !isLoading;
            UseWaitCursor = isLoading;

            ApplyButtonState();
        }

        public void ShowCreatedApplication(
            int localApplicationId,
            string applicantName,
            string nationalNo,
            string licenseClassName,
            decimal applicationFee,
            string createdBy)
        {
            var culture = CultureInfo.CurrentCulture;
            string safeApplicant = string.IsNullOrWhiteSpace(applicantName) ? "—" : applicantName.Trim();
            string safeNationalNo = string.IsNullOrWhiteSpace(nationalNo) ? "—" : nationalNo.Trim();
            string safeClass = string.IsNullOrWhiteSpace(licenseClassName) ? "—" : licenseClassName.Trim();
            string safeCreatedBy = string.IsNullOrWhiteSpace(createdBy) ? "—" : createdBy.Trim();

            successDescription.Text =
                $"Local driving licence application #{localApplicationId} has been recorded for {safeApplicant}.";

            lblReceiptAppId.Text = $"#{localApplicationId}";
            lblReceiptStatus.Text = "● New — Ready for Vision Test";
            lblReceiptApplicant.Text = safeApplicant;
            lblReceiptNationalNo.Text = safeNationalNo;
            lblReceiptClass.Text = safeClass;
            lblReceiptMeta.Text = $"{applicationFee.ToString("C2", culture)} · {safeCreatedBy} · {DateTime.Now.ToString("dd MMM yyyy", culture)}";

            CenterSuccessCard();
        }

        private void ApplyButtonState()
        {
            NextStepButton.Enabled = !_isLoading && _canContinue;
            BackButton.Enabled = !_isLoading;

            NextStepButton.Text = _isLoading
                ? _step == ApplicationWizardStep.ApplicantInfoStep
                    ? "Saving…"
                    : "Loading…"
                : _step switch
                {
                    ApplicationWizardStep.PersonInfoStep => "Next Step",
                    ApplicationWizardStep.ApplicantInfoStep => "Confirm & Save",
                    ApplicationWizardStep.CreateApplication => "Back to Applications",
                    _ => "Next Step"
                };

            int targetWidth = _step == ApplicationWizardStep.CreateApplication ? 172 : 142;
            if (NextStepButton.Width != targetWidth)
            {
                NextStepButton.Width = targetWidth;
            }

            PositionFooterControls();
        }

        private void PositionFooterControls()
        {
            if (footerPanel is null || BackButton is null || NextStepButton is null || lblMessage is null)
                return;

            NextStepButton.Left = footerPanel.ClientSize.Width - 14 - NextStepButton.Width;
            lblMessage.Left = BackButton.Right + 14;
            lblMessage.Width = Math.Max(80, NextStepButton.Left - lblMessage.Left - 14);
        }

        private void UpdateStepIndicators()
        {
            var buttons = new[]
            {
                guna2Button1,
                guna2Button2,
                guna2Button3
            };

            var labels = new[]
            {
                personStepLabel,
                classStepLabel,
                createdStepLabel
            };

            int currentStep = (int)_step;

            for (int index = 0; index < buttons.Length; index++)
            {
                int stepNumber = index + 1;
                bool reached = stepNumber <= currentStep;

                Color fill = reached ? Color.FromArgb(13, 148, 136) : Color.FromArgb(226, 232, 240);
                Color fore = reached ? Color.White : Color.FromArgb(100, 116, 139);

                buttons[index].Text = (stepNumber < currentStep || _step == ApplicationWizardStep.CreateApplication)
                    ? "✓"
                    : stepNumber.ToString();

                buttons[index].FillColor = fill;
                buttons[index].ForeColor = fore;
                buttons[index].DisabledState.FillColor = fill;
                buttons[index].DisabledState.ForeColor = fore;

                labels[index].ForeColor = reached
                    ? Color.FromArgb(13, 148, 136)
                    : Color.FromArgb(100, 116, 139);
            }

            StepProgressBar.Value = (currentStep - 1) * 50;
        }

        private void CenterSuccessCard()
        {
            if (successCard is null || successPanel is null)
                return;

            int x = Math.Max(0, (successPanel.ClientSize.Width - successCard.Width) / 2);
            int y = Math.Max(0, (successPanel.ClientSize.Height - successCard.Height) / 2);
            successCard.Location = new Point(x, y);
        }

        private static void PaintSuccessCardAccent(object? sender, PaintEventArgs e)
        {
            if (sender is not Control card || card.Width <= 4 || card.Height <= 4)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath cardPath = CreateRoundedRectPath(
                new RectangleF(0.5f, 0.5f, card.Width - 1.5f, card.Height - 1.5f),
                14f);

            GraphicsState state = g.Save();
            try
            {
                g.SetClip(cardPath);
                g.FillRectangle(SuccessCardAccentBrush, new RectangleF(0f, 0f, card.Width, 4.5f));
            }
            finally
            {
                g.Restore(state);
            }
        }

        private static void PaintSuccessBadge(object? sender, PaintEventArgs e)
        {
            if (sender is not Control badge)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new RectangleF(2f, 2f, badge.Width - 4f, badge.Height - 4f);
            g.FillEllipse(SuccessBadgeFillBrush, rect);
            g.DrawEllipse(SuccessBadgeBorderPen, rect);

            float cx = rect.X + rect.Width / 2f;
            float cy = rect.Y + rect.Height / 2f;
            g.DrawLines(SuccessBadgeCheckPen, new[]
            {
                new PointF(cx - 9f, cy + 0.5f),
                new PointF(cx - 2.5f, cy + 7f),
                new PointF(cx + 10f, cy - 6.5f)
            });
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
        {
            float diameter = Math.Max(2f, radius * 2f);
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }
    }
}
