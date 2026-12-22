#nullable enable
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public interface IPeopleView : ILoadablePagedListView<GetAllPersonResponse>
    {
        event EventHandler? AddPersonRequested;
        event EventHandler<int>? ViewPersonRequested;
        event EventHandler<int>? EditPersonRequested;
        event EventHandler<int>? DeletePersonRequested;

        int SelectedFilterIndex { get; }

        void SetCanDelete(bool canDelete);
        bool ConfirmDelete(int personId);
        void ShowSuccess(string message);
    }
}
