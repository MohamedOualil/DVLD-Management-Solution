#nullable enable
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Persons.Detail
{
    public partial class PersonDetailControl : UserControl
    {
        private static readonly Image MaleGenderBitmap = Properties.Resources.MaleIcon;
        private static readonly Image FemaleGenderBitmap = Properties.Resources.FemaleIcon;
        private static readonly Image CalendarIconBitmap = Properties.Resources.icons8_date_16;
        private readonly ToolTip _toolTip = new();

        public PersonDetailControl()
        {
            InitializeComponent();
            pbPhoto.Image = PersonPhotoHelper.DefaultAvatar;
            pictureBox4.Image = CalendarIconBitmap;
            Disposed += (_, _) =>
            {
                PersonPhotoHelper.Clear(pbPhoto, fallbackImage: null);
                _toolTip.Dispose();
            };
        }

        public void ClearPhoto() => PersonPhotoHelper.Clear(pbPhoto);

        public void PersonInitialized(PersonResponse personDto)
        {
            ArgumentNullException.ThrowIfNull(personDto);

            lblPersonId.Text = personDto.PersonId > 0 ? $"#{personDto.PersonId}" : "—";
            SetTextWithTooltip(lblNationalNo, personDto.NationalNo);
            lblDateOfBirth.Text = personDto.DateOfBirth == default
                ? "—"
                : personDto.DateOfBirth.ToString("dd MMM yyyy");
            SetTextWithTooltip(lblFullName, personDto.GetFullName());
            SetTextWithTooltip(lblAddress, personDto.GetFullAddress());
            SetTextWithTooltip(lblEmail, personDto.Email);
            lblPhone.Text = string.IsNullOrWhiteSpace(personDto.Phone) ? "—" : personDto.Phone;

            PersonPhotoHelper.LoadFromBytes(pbPhoto, personDto.Photo);
            ApplyGender((byte)personDto.Gender);
        }

        private void SetTextWithTooltip(Label label, string? value)
        {
            string text = string.IsNullOrWhiteSpace(value) ? "—" : value;
            label.Text = text;
            _toolTip.SetToolTip(label, text == "—" ? null : text);
        }

        private void ApplyGender(byte genderValue)
        {
            string display = Enum.IsDefined(typeof(DVLD.Contracts.Enums.Gender), genderValue)
                ? ((DVLD.Contracts.Enums.Gender)genderValue).ToString()
                : "—";
            lblGender.Text = display;

            GenderIcon.Image = display switch
            {
                "Male" => MaleGenderBitmap,
                "Female" => FemaleGenderBitmap,
                _ => null
            };
        }
    }
}
