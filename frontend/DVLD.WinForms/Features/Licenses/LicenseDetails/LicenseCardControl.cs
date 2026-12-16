#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.InternationalLicenses;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.LicenseDetails
{
    public partial class LicenseCardControl : UserControl
    {
        private static readonly Image MaleGenderBitmap = Properties.Resources.MaleIcon;
        private static readonly Image FemaleGenderBitmap = Properties.Resources.FemaleIcon;

        public LicenseCardControl()
        {
            InitializeComponent();
            Disposed += (_, _) => PersonPhotoHelper.Clear(pbPhoto, fallbackImage: null);
        }

        public void LicenseInitialized(GetLicenseDetailResponse licenseDto)
        {
            ArgumentNullException.ThrowIfNull(licenseDto);

            ApplyCardData(
                className: licenseDto.ClassName,
                classDescription: "Official Driving License Credential",
                fullName: licenseDto.FullName,
                licenseId: licenseDto.LicenseId,
                driverId: licenseDto.DriverId,
                nationalNo: licenseDto.NationalNo,
                gender: licenseDto.Gender,
                dateOfBirth: licenseDto.DateOfBirth,
                issueDate: licenseDto.IssueDate,
                expirationDate: licenseDto.ExpirationDate,
                licenseClass: licenseDto.ClassName,
                issueReason: FormatIssueReason(licenseDto.IssueReason, firstTimeLabel: "First Time"),
                notes: licenseDto.Notes,
                photo: licenseDto.Photo,
                isDetained: licenseDto.IsDetained,
                isActive: licenseDto.IsActive);
        }

        public void LicenseInitialized(GetInternationalLicenseResponse intlDto)
        {
            ArgumentNullException.ThrowIfNull(intlDto);

            ApplyCardData(
                className: "International Driving Permit",
                classDescription: $"Linked Local License #{intlDto.LicenseId}",
                fullName: intlDto.FullName,
                licenseId: intlDto.InternationalLicenseId,
                driverId: intlDto.DriverId,
                nationalNo: intlDto.NationalNo,
                gender: intlDto.Gender,
                dateOfBirth: intlDto.DateOfBirth,
                issueDate: intlDto.IssueDate,
                expirationDate: intlDto.ExpirationDate,
                licenseClass: $"Class 3 / Local #{intlDto.LicenseId}",
                issueReason: FormatIssueReason(intlDto.IssueReason, firstTimeLabel: "International Permit"),
                notes: $"Issued against Local License #{intlDto.LicenseId} (App #{intlDto.ApplicationId}).",
                photo: intlDto.Photo,
                isDetained: intlDto.IsDetained,
                isActive: intlDto.IsActive);
        }

        private void ApplyCardData(
            string? className,
            string? classDescription,
            string? fullName,
            int licenseId,
            int driverId,
            string? nationalNo,
            int gender,
            DateTime dateOfBirth,
            DateTime issueDate,
            DateTime expirationDate,
            string? licenseClass,
            string issueReason,
            string? notes,
            byte[]? photo,
            bool isDetained,
            bool isActive)
        {
            lblClassName.Text = FormatText(className);
            lblClassDesc.Text = FormatText(classDescription, "Official Driving License Credential");
            lblFullName.Text = FormatText(fullName);
            lblLicenseNo.Text = $"#{licenseId}";
            lblDriverId.Text = $"#{driverId}";
            lblNationalNo.Text = FormatText(nationalNo);
            lblDateOfBirth.Text = dateOfBirth.ToString("dd MMM yyyy");
            lblIssueDate.Text = issueDate.ToString("dd MMM yyyy");
            lblExpirationDate.Text = expirationDate.ToString("dd MMM yyyy");
            lblLicenseClass.Text = FormatText(licenseClass);
            lblIssueReason.Text = FormatText(issueReason);
            lblNotes.Text = FormatText(notes, "No restrictions or special notes recorded.");

            ApplyGender(gender);
            PersonPhotoHelper.LoadFromBytes(pbPhoto, photo);
            ApplyCredentialValidity(isDetained, isActive, expirationDate);
        }

        private void ApplyGender(int gender)
        {
            switch (gender)
            {
                case (int)Gender.Male:
                    lblGender.Text = "Male";
                    GenderIcon.Image = MaleGenderBitmap;
                    break;
                case (int)Gender.Female:
                    lblGender.Text = "Female";
                    GenderIcon.Image = FemaleGenderBitmap;
                    break;
                default:
                    lblGender.Text = "—";
                    GenderIcon.Image = null;
                    break;
            }
        }

        private void ApplyCredentialValidity(bool isDetained, bool isActive, DateTime expirationDate)
        {
            bool isDateExpired = expirationDate.Date < DateTime.Today;
            lblExpirationDate.ForeColor = isDateExpired
                ? UITheme.WarningText
                : UITheme.HeadingInk;

            if (isDetained)
            {
                ApplyStatusStyle(
                    pillFill: UITheme.DangerBg,
                    pillFore: UITheme.DangerText,
                    pillText: "● Detained",
                    detainedFill: UITheme.DangerBg,
                    detainedBorder: Color.FromArgb(252, 165, 165),
                    detainedDotColor: UITheme.DangerText,
                    detainedFore: Color.FromArgb(153, 27, 27),
                    detainedText: "Hold / Detained");
                lblExpires.Text = "Credential currently detained";
                lblExpires.ForeColor = UITheme.DangerText;
                return;
            }

            if (isDateExpired || !isActive)
            {
                ApplyStatusStyle(
                    pillFill: UITheme.WarningBg,
                    pillFore: UITheme.WarningText,
                    pillText: isDateExpired ? "● Expired" : "● Inactive",
                    detainedFill: UITheme.NeutralBg,
                    detainedBorder: UITheme.NeutralBorder,
                    detainedDotColor: UITheme.SuccessText,
                    detainedFore: UITheme.NeutralText,
                    detainedText: "Clear Record");
                lblExpires.Text = isDateExpired
                    ? $"Expired on {expirationDate:dd MMM yyyy}"
                    : "Inactive credential";
                lblExpires.ForeColor = UITheme.WarningText;
                return;
            }

            ApplyStatusStyle(
                pillFill: UITheme.SuccessBg,
                pillFore: UITheme.SuccessText,
                pillText: "● Active",
                detainedFill: UITheme.NeutralBg,
                detainedBorder: UITheme.NeutralBorder,
                detainedDotColor: UITheme.SuccessText,
                detainedFore: UITheme.NeutralText,
                detainedText: "Clear Record");
            lblExpires.ForeColor = UITheme.SuccessText;

            int daysLeft = (expirationDate.Date - DateTime.Today).Days;
            lblExpires.Text = daysLeft > 365
                ? $"Valid  •  {daysLeft / 365} yr {(daysLeft % 365) / 30} mo left"
                : daysLeft > 0
                    ? $"Valid  •  {daysLeft} days left"
                    : "Expires today";
        }

        private void ApplyStatusStyle(
            Color pillFill,
            Color pillFore,
            string pillText,
            Color detainedFill,
            Color detainedBorder,
            Color detainedDotColor,
            Color detainedFore,
            string detainedText)
        {
            statusPill.FillColor = pillFill;
            lblStatusText.ForeColor = pillFore;
            lblStatusText.Text = pillText;

            detainedPill.FillColor = detainedFill;
            detainedPill.BorderColor = detainedBorder;
            lblDetainedDot.ForeColor = detainedDotColor;
            lblDetainedText.ForeColor = detainedFore;
            lblDetainedText.Text = detainedText;
        }

        private static string FormatText(string? value, string fallback = "—")
            => string.IsNullOrWhiteSpace(value) ? fallback : value;

        private static string FormatIssueReason(IssueReasonEnum reason, string firstTimeLabel)
            => reason switch
            {
                IssueReasonEnum.FirstTime => firstTimeLabel,
                IssueReasonEnum.Renew => "Renewal",
                IssueReasonEnum.DamagedReplacement => "Damaged Replacement",
                IssueReasonEnum.LostReplacement => "Lost Replacement",
                _ => reason.ToString()
            };
    }
}
