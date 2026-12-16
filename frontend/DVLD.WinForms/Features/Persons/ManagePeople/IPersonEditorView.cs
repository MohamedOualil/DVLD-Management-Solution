#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public sealed record PersonEditorData(
        string FirstName,
        string SecondName,
        string ThirdName,
        string LastName,
        string NationalNo,
        DateTime DateOfBirth,
        Gender Gender,
        string Phone,
        string Email,
        string City,
        string Street)
    {
        public static PersonEditorData Empty => new(
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            new DateTime(1995, 1, 1),
            Gender.Male,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty);
    }

    public interface IPersonEditorView : IEditorDialogView
    {
        event EventHandler? SelectPhotoRequested;
        event EventHandler? RemovePhotoRequested;

        void Populate(PersonEditorData data);
        PersonEditorData ReadFormData();

        void SetCreateMode();
        void SetEditMode(int personId, string? nationalNo = null);
        string? BrowsePhotoFile(string title);
        void DisplayPhoto(byte[]? photoBytes);
        void SetRemovePhotoVisible(bool visible);
        void SetFooterHint(string message);
    }
}
