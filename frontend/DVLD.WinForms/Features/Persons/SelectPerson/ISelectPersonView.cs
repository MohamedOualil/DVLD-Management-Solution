using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Persons.SelectPerson
{
    public interface ISelectPersonView : IValidatableView
    {
        event EventHandler? SearchRequested;
        event EventHandler? SearchCriteriaChanged;

        string SearchTerm { get; }
        int SelectedFilterIndex { get; }
        void LoadPersonInfo(PersonResponse personDto);
        void ShowError(string message);
        void ClearPersonInfo();
        void ResetSearch();
        void SetLoading(bool isLoading);
    }
}
