#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public class ServiceFeesPresenter : EditorPresenterBase<IServiceFeesView>
    {
        private readonly IAdministrationService _administrationService;
        private readonly IValidationService _validation;
        private List<ServiceFeeItemDto> _catalog = [];
        private ServiceFeeItemDto? _selectedItem;
        private int _loadVersion;
        private bool _isDirty;

        public ServiceFeesPresenter(
            IServiceFeesView view,
            IAdministrationService administrationService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _administrationService = administrationService;
            _validation = validation;

            View.LoadRequested += OnLoadRequested;
            View.FilterChanged += OnFilterChanged;
            View.FeeSelected += OnFeeSelected;
            View.EditorInputChanged += OnEditorInputChanged;
            View.SaveRequested += OnSaveRequested;
            View.ResetEditorRequested += OnResetEditorRequested;
        }

        private async void OnLoadRequested(object? sender, EventArgs e)
        {
            await LoadFeesAsync();
        }

        private async Task LoadFeesAsync()
        {
            if (IsDisposed) return;

            int version = ++_loadVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetBanner("Loading Fee Schedule", "Fetching application service fees and examination prices...", HeaderBadgeTone.Info);
            try
            {
                var result = await _administrationService.GetAllFeeTypesAsync(ct);
                if (IsDisposed || ct.IsCancellationRequested || version != _loadVersion) return;

                if (result.IsSuccess && result.Data is not null)
                {
                    _catalog = result.Data;
                    ApplyFilterAndSelection(preserveSelection: true);

                    View.SetBanner(
                        "Live Fee Schedule Connected",
                        $"Loaded {_catalog.Count} configurable service and exam fee items from the API.",
                        HeaderBadgeTone.Success);
                }
                else
                {
                    View.SetBanner("Unable to Load Fee Schedule", result.Error.ToDisplayMessage("Fee schedule request failed."), HeaderBadgeTone.Danger);
                }
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch
            {
                if (!IsDisposed && version == _loadVersion)
                    View.SetBanner("Connection Error", "Unable to retrieve service and exam fee schedules.", HeaderBadgeTone.Danger);
            }
        }

        private void OnFilterChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving) return;
            ApplyFilterAndSelection(preserveSelection: true);
        }

        private void ApplyFilterAndSelection(bool preserveSelection)
        {
            string term = View.FilterSearchTerm;
            int filterIdx = View.FilterCategoryIndex;

            var filtered = _catalog.Where(item =>
            {
                if (filterIdx == 1 && item.Category != FeeCategory.ApplicationService)
                    return false;
                if (filterIdx == 2 && item.Category != FeeCategory.TestExam)
                    return false;

                if (string.IsNullOrWhiteSpace(term))
                    return true;

                return item.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || item.CodeLabel.Contains(term, StringComparison.OrdinalIgnoreCase)
                    || item.CategoryLabel.Contains(term, StringComparison.OrdinalIgnoreCase);
            }).ToList();

            ServiceFeeItemDto? current = preserveSelection ? _selectedItem : null;
            ServiceFeeItemDto? nextSelection = current is not null
                ? filtered.FirstOrDefault(x => x.Id == current.Id && x.Category == current.Category) ?? filtered.FirstOrDefault()
                : filtered.FirstOrDefault();

            View.DisplayFees(filtered, nextSelection?.Id, nextSelection?.Category);

            if (nextSelection is null)
            {
                _selectedItem = null;
                _isDirty = false;
                _navigationService.HasChanges = false;
                View.ClearEditor("No fee items match the current filter.");
                return;
            }

            bool isSameSelection = current is not null
                && nextSelection.Id == current.Id
                && nextSelection.Category == current.Category;

            if (!isSameSelection)
            {
                _selectedItem = nextSelection;
                _isDirty = false;
                _navigationService.HasChanges = false;
                View.PopulateEditor(nextSelection);
            }
        }

        private void OnFeeSelected(object? sender, (int Id, FeeCategory Category) key)
        {
            if (IsDisposed || IsSaving) return;

            if (_selectedItem is not null && key.Id == _selectedItem.Id && key.Category == _selectedItem.Category)
                return;

            if (_isDirty && !View.ConfirmDiscardChanges())
            {
                if (_selectedItem is not null)
                    View.SelectFeeInGrid(_selectedItem.Id, _selectedItem.Category);
                return;
            }

            var match = _catalog.FirstOrDefault(x => x.Id == key.Id && x.Category == key.Category);
            if (match is null) return;

            _selectedItem = match;
            _isDirty = false;
            SetDirty(false);
            View.PopulateEditor(match);
        }

        private void OnEditorInputChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || _selectedItem is null) return;

            bool titleChanged = !string.Equals(View.FeeTitleInput, _selectedItem.Title, StringComparison.Ordinal);
            bool descChanged = _selectedItem.Category == FeeCategory.TestExam
                && !string.Equals(View.FeeDescriptionInput, _selectedItem.Description, StringComparison.Ordinal);
            bool feeChanged = !FluentValidationExtensions.TryParseStrictNonNegativeDecimal(View.FeeAmountInput, out decimal parsedFee)
                || parsedFee != _selectedItem.Fees;

            _isDirty = titleChanged || descChanged || feeChanged;
            SetDirty(_isDirty);
            View.SetEditorState(
                hasSelection: true,
                isDirty: _isDirty,
                isSaving: false,
                BuildEditorHint(_selectedItem, _isDirty));
        }

        private static string BuildEditorHint(ServiceFeeItemDto item, bool isDirty)
        {
            if (isDirty)
                return $"Unsaved changes for {item.CodeLabel} — click Save Fee Changes to apply.";

            return item.Category == FeeCategory.TestExam
                ? $"Editing {item.CodeLabel} — modify title, fee, or description and click Save Fee Changes."
                : $"Editing {item.CodeLabel} — description is system managed for application service fees.";
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || _selectedItem is null) return;

            string title = View.FeeTitleInput;
            string description = View.FeeDescriptionInput;
            string feeRaw = View.FeeAmountInput;

            var input = new ServiceFeeData(title, feeRaw, description, _selectedItem.Category);
            if (!TryValidate(_validation, input))
                return;

            FluentValidationExtensions.TryParseStrictNonNegativeDecimal(feeRaw, out decimal parsedFee);

            await RunSavingAsync(async () =>
            {
                View.SetEditorState(hasSelection: true, isDirty: true, isSaving: true, "Saving fee changes…");
                try
                {
                    var request = new UpdateServiceFeeRequest
                    {
                        Title = title,
                        Description = _selectedItem.Category == FeeCategory.TestExam ? description : _selectedItem.Description,
                        Fees = decimal.Round(parsedFee, 2)
                    };

                    var response = await _administrationService.UpdateFeeTypeAsync(_selectedItem.Id, _selectedItem.Category, request);
                    if (IsDisposed) return;

                    if (response.IsSuccess && response.Data is not null)
                    {
                        int idx = _catalog.FindIndex(x => x.Id == _selectedItem.Id && x.Category == _selectedItem.Category);
                        if (idx >= 0)
                            _catalog[idx] = response.Data;
                        _selectedItem = response.Data;
                        _isDirty = false;
                        SetDirty(false);

                        ApplyFilterAndSelection(preserveSelection: true);
                        View.PopulateEditor(response.Data);
                        View.SetBanner(
                            "Fee Updated",
                            $"Saved {response.Data.CodeLabel} ({response.Data.Title}) at {response.Data.Fees:C2}.",
                            HeaderBadgeTone.Success);
                        View.ShowSuccess($"Saved {response.Data.CodeLabel} ({response.Data.Title}) at {response.Data.Fees:C2}.");
                    }
                    else
                    {
                        View.SetEditorState(hasSelection: true, isDirty: true, isSaving: false, "Save failed — review highlighted fields.");
                        ApplyApiError(response.Error, "Unable to update fee entry.");
                    }
                }
                catch
                {
                    if (!IsDisposed)
                    {
                        View.SetEditorState(hasSelection: true, isDirty: true, isSaving: false, "Connection error while saving.");
                        View.SetBanner("Connection Error", "Unable to save fee changes.", HeaderBadgeTone.Danger);
                    }
                }
            });
        }

        private void OnResetEditorRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || _selectedItem is null) return;
            _isDirty = false;
            SetDirty(false);
            View.PopulateEditor(_selectedItem);
        }

        protected override void OnDisposing()
        {
            ++_loadVersion;

            View.LoadRequested -= OnLoadRequested;
            View.FilterChanged -= OnFilterChanged;
            View.FeeSelected -= OnFeeSelected;
            View.EditorInputChanged -= OnEditorInputChanged;
            View.SaveRequested -= OnSaveRequested;
            View.ResetEditorRequested -= OnResetEditorRequested;
        }
    }
}
