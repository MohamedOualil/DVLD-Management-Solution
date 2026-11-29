#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public partial class ServiceFeesControl : UserControl, IServiceFeesView
    {
        private static readonly Image s_iconSearch = Properties.Resources.icons8_search_32;

        private readonly FormErrorComponent _errors;
        private bool _suppressEditorSignals;
        private bool _suppressSelectionChanged;
        private bool _hasSelection;
        private bool _isDirty;
        private bool _isSaving;
        private string _defaultHint = "Select a fee item from the left to edit its title and fee.";

        public event EventHandler? LoadRequested;
        public event EventHandler? FilterChanged;
        public event EventHandler<(int Id, FeeCategory Category)>? FeeSelected;
        public event EventHandler? EditorInputChanged;
        public event EventHandler? SaveRequested;
        public event EventHandler? ResetEditorRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilterSearchTerm => txtSearchFee.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int FilterCategoryIndex => cmbCategoryFilter.SelectedIndex;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FeeTitleInput => txtFeeTitle.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FeeAmountInput => txtFeeAmount.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FeeDescriptionInput => txtFeeDescription.Text.Trim();

        public ServiceFeesControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            DataGridViewUIHelper.AttachSmoothRowHover(feesGrid, UITheme.HoverRowBg, Color.White, Color.FromArgb(250, 252, 255));

            txtSearchFee.IconLeft = s_iconSearch;
            txtSearchFee.IconLeftSize = new Size(16, 16);
            txtSearchFee.TextOffset = new Point(0, 0);
            cmbCategoryFilter.SelectedIndex = 0;

            txtSearchFee.TextChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);
            cmbCategoryFilter.SelectedIndexChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);
            feesGrid.SelectionChanged += OnGridSelectionChanged;
            txtFeeTitle.TextChanged += (_, _) => RaiseEditorInputChanged();
            txtFeeAmount.TextChanged += (_, _) => RaiseEditorInputChanged();
            txtFeeDescription.TextChanged += (_, _) => RaiseEditorInputChanged();

            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => ResetEditorRequested?.Invoke(this, EventArgs.Empty);

            _errors = new FormErrorComponent(this)
                .UseStatusBanner(statusBanner, "Save Failed")
                .UseFooter(
                    pageActionFooter,
                    () => _defaultHint,
                    canSubmitProvider: () => _hasSelection && _isDirty,
                    isBusyProvider: () => _isSaving,
                    resetFooterOnClear: true)
                .RegisterField("Title", txtFeeTitle)
                .RegisterField("Amount", txtFeeAmount, aliases: "Fees")
                .RegisterField("Description", txtFeeDescription);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S) && _hasSelection && _isDirty && !_isSaving)
            {
                SaveRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ServiceFeesControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayFees(IEnumerable<ServiceFeeItemDto> fees, int? selectedId = null, FeeCategory? selectedCategory = null)
        {
            DataGridViewRow? toSelect = null;
            _suppressSelectionChanged = true;
            feesGrid.SelectionChanged -= OnGridSelectionChanged;
            feesGrid.SuspendLayout();
            try
            {
                feesGrid.Rows.Clear();

                if (fees is not null)
                {
                    foreach (var item in fees)
                    {
                        int rowIndex = feesGrid.Rows.Add();
                        var row = feesGrid.Rows[rowIndex];
                        row.Tag = item;
                        row.Cells["Code"].Value = item.CodeLabel;
                        row.Cells["Category"].Value = item.CategoryLabel;
                        row.Cells["Title"].Value = item.Title;
                        row.Cells["Fee"].Value = item.Fees;

                        if (selectedId.HasValue && selectedCategory.HasValue &&
                            item.Id == selectedId.Value && item.Category == selectedCategory.Value)
                        {
                            toSelect = row;
                        }
                    }
                }

                if (toSelect is null && feesGrid.Rows.Count > 0)
                    toSelect = feesGrid.Rows[0];

                if (toSelect is not null)
                    toSelect.Selected = true;
            }
            finally
            {
                feesGrid.ResumeLayout();
                feesGrid.SelectionChanged += OnGridSelectionChanged;
                _suppressSelectionChanged = false;
            }
        }

        public void SelectFeeInGrid(int id, FeeCategory category)
        {
            _suppressSelectionChanged = true;
            try
            {
                foreach (DataGridViewRow row in feesGrid.Rows)
                {
                    if (row.Tag is ServiceFeeItemDto item && item.Id == id && item.Category == category)
                    {
                        feesGrid.ClearSelection();
                        row.Selected = true;
                        break;
                    }
                }
            }
            finally
            {
                _suppressSelectionChanged = false;
            }
        }

        public bool ConfirmDiscardChanges()
        {
            return ConfirmDialog.Confirm(
                this,
                "Discard Unsaved Changes?",
                "You have unsaved changes to the current fee item. Discard them and switch rows?",
                confirmText: "Discard",
                cancelText: "Keep Editing",
                tone: ConfirmDialogTone.Warning);
        }

        public void PopulateEditor(ServiceFeeItemDto item)
        {
            ArgumentNullException.ThrowIfNull(item);

            _errors.ClearFieldErrors();
            bool descriptionEditable = item.Category == FeeCategory.TestExam;
            _defaultHint = descriptionEditable
                ? $"Editing {item.CodeLabel} — modify title, fee, or description and click Save Fee Changes."
                : $"Editing {item.CodeLabel} — description is system managed for application service fees.";

            _suppressEditorSignals = true;
            using (_errors.SuppressUpdates())
            {
                try
                {
                    btnCodePill.Text = item.CodeLabel;
                    btnCodePill.FillColor = item.Category == FeeCategory.ApplicationService
                        ? Color.FromArgb(240, 253, 250)
                        : Color.FromArgb(245, 243, 255);
                    btnCodePill.BorderColor = item.Category == FeeCategory.ApplicationService
                        ? Color.FromArgb(153, 246, 228)
                        : Color.FromArgb(221, 214, 254);
                    btnCodePill.ForeColor = item.Category == FeeCategory.ApplicationService
                        ? Color.FromArgb(15, 118, 110)
                        : Color.FromArgb(109, 40, 217);

                    lblCategoryValue.Text = item.CategoryLabel;
                    lblDescriptionCaption.Text = descriptionEditable ? "DESCRIPTION" : "DESCRIPTION (SYSTEM MANAGED)";
                    txtFeeTitle.Text = item.Title;
                    txtFeeAmount.Text = item.Fees.ToString("0.00", CultureInfo.InvariantCulture);
                    txtFeeDescription.Text = item.Description;
                    txtFeeDescription.Tag = descriptionEditable;
                }
                finally
                {
                    _suppressEditorSignals = false;
                }
            }

            SetEditorState(
                hasSelection: true,
                isDirty: false,
                isSaving: false,
                _defaultHint);
        }

        public void ClearEditor(string hint)
        {
            _errors.ClearFieldErrors();
            _defaultHint = hint;

            _suppressEditorSignals = true;
            using (_errors.SuppressUpdates())
            {
                try
                {
                    btnCodePill.Text = "NO SELECTION";
                    btnCodePill.FillColor = Color.FromArgb(248, 250, 252);
                    btnCodePill.BorderColor = Color.FromArgb(226, 232, 240);
                    btnCodePill.ForeColor = Color.FromArgb(71, 85, 105);

                    lblCategoryValue.Text = "—";
                    lblDescriptionCaption.Text = "DESCRIPTION";
                    txtFeeTitle.Clear();
                    txtFeeAmount.Clear();
                    txtFeeDescription.Clear();
                    txtFeeDescription.Tag = false;
                }
                finally
                {
                    _suppressEditorSignals = false;
                }
            }

            SetEditorState(hasSelection: false, isDirty: false, isSaving: false, hint);
        }

        public void SetBanner(string title, string description, HeaderBadgeTone tone)
        {
            statusBanner.SetBanner(title, description, tone);
        }

        public void SetEditorState(bool hasSelection, bool isDirty, bool isSaving, string hint)
        {
            _hasSelection = hasSelection;
            _isDirty = hasSelection && isDirty;
            _isSaving = isSaving;

            bool descriptionEditable = txtFeeDescription.Tag is bool canEditDesc && canEditDesc;
            txtFeeTitle.Enabled = hasSelection && !isSaving;
            txtFeeAmount.Enabled = hasSelection && !isSaving;
            txtFeeDescription.Enabled = hasSelection && !isSaving && descriptionEditable;

            pageActionFooter.SetBusy(isSaving, "Saving…");
            if (!isSaving)
            {
                pageActionFooter.SetState(hasSelection && isDirty, hint);
            }
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);

        private void OnGridSelectionChanged(object? sender, EventArgs e)
        {
            if (_suppressSelectionChanged || feesGrid.SelectedRows.Count == 0)
                return;

            if (feesGrid.SelectedRows[0].Tag is ServiceFeeItemDto item)
                FeeSelected?.Invoke(this, (item.Id, item.Category));
        }

        private void RaiseEditorInputChanged()
        {
            if (!_suppressEditorSignals)
                EditorInputChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
