#nullable enable
using DVLD.Contracts.InternationalLicenses;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.LicenseDetails
{
    public partial class LicenseCardForm : Form
    {
        public LicenseCardForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            CancelButton = closeButton;
            closeButton.Click += (_, _) => Close();

            ModalDialogShellHelper.Attach(
                this,
                borderRadius: 11f,
                onEscape: Close,
                headerPanel,
                headerAccentBar,
                headerDivider,
                bodyPanel,
                footerPanel,
                footerDivider);
        }

        public void DisplayLicense(GetLicenseDetailResponse licenseDto)
        {
            ArgumentNullException.ThrowIfNull(licenseDto);

            titleLabel.Text = "Driving License Credential";
            headerIconLabel.Text = "DL";
            licenseCardControl1.LicenseInitialized(licenseDto);
            subtitleLabel.Text = $"License #{licenseDto.LicenseId}  •  Driver ID #{licenseDto.DriverId}  •  National No: {licenseDto.NationalNo}";
            ApplyValidityBadge(licenseDto.IsDetained, licenseDto.IsActive, licenseDto.ExpirationDate, "License");
        }

        public void DisplayInternationalLicense(GetInternationalLicenseResponse intlDto)
        {
            ArgumentNullException.ThrowIfNull(intlDto);

            titleLabel.Text = "International Driving Permit";
            headerIconLabel.Text = "IP";
            licenseCardControl1.LicenseInitialized(intlDto);
            subtitleLabel.Text = $"Permit #{intlDto.InternationalLicenseId}  •  Local #{intlDto.LicenseId}  •  Driver ID #{intlDto.DriverId}";
            ApplyValidityBadge(intlDto.IsDetained, intlDto.IsActive, intlDto.ExpirationDate, "Permit");
        }

        private void ApplyValidityBadge(bool isDetained, bool isActive, DateTime expirationDate, string credentialNoun)
        {
            if (isDetained)
            {
                ApplyRecordStatus(
                    fill: UITheme.DangerBg,
                    border: Color.FromArgb(252, 165, 165),
                    fore: UITheme.DangerText,
                    text: $"● Detained {credentialNoun}");
                return;
            }

            if (expirationDate.Date < DateTime.Today || !isActive)
            {
                bool isExpired = expirationDate.Date < DateTime.Today;
                ApplyRecordStatus(
                    fill: UITheme.WarningBg,
                    border: UITheme.WarningBorder,
                    fore: UITheme.WarningText,
                    text: isExpired ? $"● Expired {credentialNoun}" : $"● Inactive {credentialNoun}");
                return;
            }

            ApplyRecordStatus(
                fill: UITheme.SuccessBg,
                border: UITheme.SuccessBorder,
                fore: UITheme.SuccessText,
                text: $"● Active {credentialNoun}");
        }

        private void ApplyRecordStatus(Color fill, Color border, Color fore, string text)
        {
            recordStatusBadge.FillColor = fill;
            recordStatusBadge.BorderColor = border;
            lblRecordStatus.ForeColor = fore;
            lblRecordStatus.Text = text;
        }
    }
}
