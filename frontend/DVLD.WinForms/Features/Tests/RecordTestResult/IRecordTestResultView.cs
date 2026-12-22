#nullable enable
using DVLD.Contracts.Tests;
using System;

namespace DVLD.WinForms.Features.Tests.RecordTestResult
{
    public interface IRecordTestResultView
    {
        event EventHandler? SaveRequested;
        event EventHandler? HasChangesRequested;
        bool? Passed { get; }
        string Notes { get; }
        void DisplayScreen(RecordTestResultScreenResponse screen);
        void SetRecordingAvailability(bool allowed, string message);
        void SetSaving(bool isSaving);
        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowWarning(string message);
    }
}
