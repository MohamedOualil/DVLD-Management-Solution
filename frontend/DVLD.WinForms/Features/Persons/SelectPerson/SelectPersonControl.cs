#nullable enable
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Persons.SelectPerson
{
    public partial class SelectPersonControl : UserControl, ISelectPersonView
    {
        private static readonly Image SearchIcon = Properties.Resources.icons8_search_32;

        private readonly FormErrorComponent _errors;
        private bool _isLoading;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => txtSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex => cbSearchBy.SelectedValue is int id ? id : -1;

        public event EventHandler? SearchRequested;
        public event EventHandler? SearchCriteriaChanged;

        public SelectPersonControl()
        {
            InitializeComponent();
            txtSearch.IconLeft = SearchIcon;
            txtSearch.IconLeftSize = new Size(16, 16);
            txtSearch.TextOffset = new Point(0, 0);
            _errors = new FormErrorComponent(this, actionVerb: "searching")
                .UseStatusBanner(statusBanner, "Search error", hideOnClear: true)
                .RegisterField("SearchTerm", txtSearch);
            LoadSearchByComboBox();
            UpdateSearchHint();
        }

        private void LoadSearchByComboBox()
        {
            var options = new List<ComboBoxItem>
            {
                new ComboBoxItem { Id = 0, Text = "Person Id" },
                new ComboBoxItem { Id = 1, Text = "National No" },
            };

            cbSearchBy.DisplayMember = nameof(ComboBoxItem.Text);
            cbSearchBy.ValueMember = nameof(ComboBoxItem.Id);
            cbSearchBy.DataSource = options;
            cbSearchBy.SelectedValue = 0;
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            if (!_isLoading)
                SearchRequested?.Invoke(this, EventArgs.Empty);
        }

        public void LoadPersonInfo(PersonResponse person)
        {
            ArgumentNullException.ThrowIfNull(person);
            _errors.ClearErrors();
            personDetailControl1.PersonInitialized(person);
            personDetailControl1.Visible = true;

            SetMessageVisible(false);

            selectionHintHeading.Text = "Applicant found";
            selectionHint.Text =
                "Check the applicant's details before continuing.";
        }
        public void ShowError(string message)
        {
            DisplayMessage(message, MessageType.Error);
        }

        public void DisplayMessage(string message, MessageType type)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                _errors.ClearErrors();
                return;
            }

            if (type is MessageType.Error or MessageType.Warning)
            {
                _errors.ShowFieldError("SearchTerm", message);
                _errors.ClearGlobalError();
                return;
            }

            _errors.ClearFieldErrors();

            statusBanner.SetBanner("Search information", message, HeaderBadgeTone.Info);
            statusBanner.AccessibleName = $"Search information. {message}";
            SetMessageVisible(true);
        }

        private void SetMessageVisible(bool visible)
        {
            statusBanner.Visible = visible;
        }

        public void ClearPersonInfo()
        {
            _errors.ClearErrors();
            personDetailControl1.ClearPhoto();
            personDetailControl1.Visible = false;
            SetMessageVisible(false);

            selectionHintHeading.Text = "Find an applicant";
            selectionHint.Text =
                "Search by person ID or national number " +
                "to load the applicant's details.";
        }

        public void ResetSearch()
        {
            _isLoading = true;
            try
            {
                txtSearch.Clear();
                cbSearchBy.SelectedValue = 0;
                UpdateSearchHint();
                ClearPersonInfo();
            }
            finally
            {
                _isLoading = false;
            }
        }

        public void SetLoading(bool isLoading)
        {
            _isLoading = isLoading;

            searchPanel.Enabled = !isLoading;
            SearchButton.Text = isLoading ? "Searching…" : "Search";
            UseWaitCursor = isLoading;
        }

        private void cbSearchBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;

            UpdateSearchHint();
            SearchCriteriaChanged?.Invoke(this, EventArgs.Empty);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading)
                return;

            SearchCriteriaChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateSearchHint()
        {
            bool byPersonId = SelectedFilterIndex == 0;

            searchCaption.Text = byPersonId
                ? "PERSON ID"
                : "NATIONAL NUMBER";

            txtSearch.PlaceholderText = byPersonId
                ? "Enter person ID"
                : "Enter national number";
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (!_isLoading)
                SearchRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public enum MessageType
    {
        Error,
        Warning,
        Info
    }
}
