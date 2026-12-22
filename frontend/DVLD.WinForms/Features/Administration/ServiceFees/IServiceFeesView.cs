#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public interface IServiceFeesView : IValidatableView
    {
        event EventHandler? LoadRequested;
        event EventHandler? FilterChanged;
        event EventHandler<(int Id, FeeCategory Category)>? FeeSelected;
        event EventHandler? EditorInputChanged;
        event EventHandler? SaveRequested;
        event EventHandler? ResetEditorRequested;

        string FilterSearchTerm { get; }
        FeeCategory? FilterCategory { get; }
        string FeeTitleInput { get; }
        string FeeAmountInput { get; }
        string FeeDescriptionInput { get; }

        void DisplayFees(IEnumerable<ServiceFeeItemDto> fees, int? selectedId = null, FeeCategory? selectedCategory = null);
        void SelectFeeInGrid(int id, FeeCategory category);
        bool ConfirmDiscardChanges();
        void PopulateEditor(ServiceFeeItemDto item);
        void ClearEditor(string hint);
        void SetBanner(string title, string description, HeaderBadgeTone tone);
        void SetEditorState(bool hasSelection, bool isDirty, bool isSaving, string hint);
        void ShowSuccess(string message);
    }
}
