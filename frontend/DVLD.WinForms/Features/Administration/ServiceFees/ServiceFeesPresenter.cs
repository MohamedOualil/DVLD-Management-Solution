#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public class ServiceFeesPresenter : BasePresenter<IServiceFeesView>
    {
        private readonly IAdministrationService _administrationService;
        private readonly IFormFeedback _feedback;
        private List<ServiceFeeItemDto> _catalog = [];
        private ServiceFeeItemDto? _selectedItem;
        private int _loadVersion;
        private bool _isSaving;
        private bool _isDirty;

        public ServiceFeesPresenter(
            IServiceFeesView view,
            IAdministrationService administrationService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _administrationService = administrationService;
            _feedback = feedback;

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

            ApiResponse<List<ServiceFeeItemDto>> response = await _administrationService.GetAllFeeTypesAsync(ct);
            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested || version != _loadVersion)
                return;

            if (response.IsNetworkError)
            {
                View.SetBanner("Connection Error", "Unable to retrieve service and exam fee schedules.", HeaderBadgeTone.Danger);
                return;
            }

            if (!response.IsSuccess || response.Data is null)
            {
                View.SetBanner("Unable to Load Fee Schedule", response.GetErrorMessage("Fee schedule request failed."), HeaderBadgeTone.Danger);
                return;
            }

            _catalog = response.Data;
            RefreshGridAndSelection();

            View.SetBanner(
                "Live Fee Schedule Connected",
                $"Loaded {_catalog.Count} configurable service and exam fee items from the API.",
                HeaderBadgeTone.Success);
        }

        private bool RefreshGridAndSelection()
        {
            List<ServiceFeeItemDto> filtered = FilterCatalog();

            ServiceFeeItemDto? nextSelection =
                filtered.FirstOrDefault(x => IsSameItem(x, _selectedItem))
                ?? filtered.FirstOrDefault();

            View.DisplayFees(filtered, nextSelection?.Id, nextSelection?.Category);

            if (nextSelection is null)
            {
                ClearSelection("No fee items match the current filter.");
                return false;
            }

            if (!IsSameItem(_selectedItem, nextSelection))
            {
                SelectItem(nextSelection);
                return false;
            }

            return true;
        }

        private List<ServiceFeeItemDto> FilterCatalog()
        {
            string term = View.FilterSearchTerm;
            FeeCategory? category = View.FilterCategory;

            return _catalog
                .Where(item => MatchesCategory(item, category) && MatchesSearchTerm(item, term))
                .ToList();
        }

        private static bool MatchesCategory(ServiceFeeItemDto item, FeeCategory? category) =>
            category is null || item.Category == category.Value;

        private static bool MatchesSearchTerm(ServiceFeeItemDto item, string term) =>
            string.IsNullOrWhiteSpace(term)
            || item.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
            || item.CodeLabel.Contains(term, StringComparison.OrdinalIgnoreCase)
            || item.CategoryLabel.Contains(term, StringComparison.OrdinalIgnoreCase);

        private static bool IsSameItem(ServiceFeeItemDto? a, ServiceFeeItemDto? b) =>
            a is not null && b is not null && a.Id == b.Id && a.Category == b.Category;

        private static bool MatchesKey(ServiceFeeItemDto? item, int id, FeeCategory category) =>
            item is not null && item.Id == id && item.Category == category;

        private void SelectItem(ServiceFeeItemDto item)
        {
            _selectedItem = item;
            _isDirty = false;
            SetDirty(false);
            View.PopulateEditor(item);
        }

        private void ClearSelection(string hint)
        {
            _selectedItem = null;
            _isDirty = false;
            SetDirty(false);
            View.ClearEditor(hint);
        }
        private void OnFilterChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving) return;
            RefreshGridAndSelection();
        }

        private void OnFeeSelected(object? sender, (int Id, FeeCategory Category) key)
        {
            if (IsDisposed || _isSaving) return;

            if (MatchesKey(_selectedItem, key.Id, key.Category))
                return;

            if (_isDirty && !View.ConfirmDiscardChanges())
            {
                if (_selectedItem is not null)
                    View.SelectFeeInGrid(_selectedItem.Id, _selectedItem.Category);
                return;
            }

            ServiceFeeItemDto? match = _catalog.FirstOrDefault(x => MatchesKey(x, key.Id, key.Category));
            if (match is null) return;

            SelectItem(match);
        }

        private void OnEditorInputChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving || _selectedItem is null) return;


            _isDirty = HasUnsavedChanges(_selectedItem);
            SetDirty(_isDirty);
            View.SetEditorState(
                hasSelection: true,
                isDirty: _isDirty,
                isSaving: false,
                BuildEditorHint(_selectedItem, _isDirty));
        }

        private bool HasUnsavedChanges(ServiceFeeItemDto original)
        {
            bool titleChanged = !string.Equals(View.FeeTitleInput, original.Title, StringComparison.Ordinal);
            bool descChanged = !string.Equals(View.FeeDescriptionInput, original.Description, StringComparison.Ordinal);
            bool feeChanged = !DecimalInputParser.TryParseNonNegative(View.FeeAmountInput, out decimal parsedFee)
                || parsedFee != original.Fees;

            return titleChanged || descChanged || feeChanged;
        }

        private static string BuildEditorHint(ServiceFeeItemDto item, bool isDirty)
        {
            return isDirty
                ? $"Unsaved changes for {item.CodeLabel} — click Save Fee Changes to apply."
                : $"Editing {item.CodeLabel} — modify title, fee, or description and click Save Fee Changes.";
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving || _selectedItem is null) return;

            ServiceFeeItemDto targetItem = _selectedItem;
            string title = View.FeeTitleInput;
            string description = View.FeeDescriptionInput;
            string feeRaw = View.FeeAmountInput;

            var input = new ServiceFeeData(title, feeRaw, description, targetItem.Category);
            if (!_feedback.Validate(input, View.Errors))
                return;

            DecimalInputParser.TryParseNonNegative(feeRaw, out decimal parsedFee);
            var request = new UpdateServiceFeeRequest
            {
                Title = title,
                Description = description,
                Fees = decimal.Round(parsedFee, 2)
            };

            _isSaving = true;
            View.SetEditorState(hasSelection: true, isDirty: true, isSaving: true, "Saving fee changes…");

            ApiResponse<ServiceFeeItemDto> response = await _administrationService.UpdateFeeTypeAsync(targetItem.Id, targetItem.Category, request);
            if (IsDisposed)
                return;

            _isSaving = false;

            if (response.IsNetworkError)
            {
                View.SetEditorState(hasSelection: true, isDirty: true, isSaving: false, "Connection error while saving.");
                View.SetBanner("Connection Error", "Unable to save fee changes.", HeaderBadgeTone.Danger);
                return;
            }

            if (!response.IsSuccess || response.Data is null)
            {
                View.SetEditorState(hasSelection: true, isDirty: true, isSaving: false, "Save failed — review highlighted fields.");
                _feedback.ShowApiError(response, View.Errors, "Unable to update fee entry.");
                return;
            }

            int idx = _catalog.FindIndex(x => IsSameItem(x, targetItem));
            if (idx >= 0)
                _catalog[idx] = response.Data;

            _selectedItem = response.Data;
            _isDirty = false;
            SetDirty(false);

            bool stillSelected = RefreshGridAndSelection();
            if (stillSelected)
                View.PopulateEditor(response.Data);

            View.SetBanner(
                "Fee Updated",
                $"Saved {response.Data.CodeLabel} ({response.Data.Title}) at {response.Data.Fees:C2}.",
                HeaderBadgeTone.Success);
            View.ShowSuccess($"Saved {response.Data.CodeLabel} ({response.Data.Title}) at {response.Data.Fees:C2}.");
        }

        private void OnResetEditorRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving || _selectedItem is null) return;

            SelectItem(_selectedItem);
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
