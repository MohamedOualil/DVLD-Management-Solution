using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Shared;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.IssueDrivingLicense;

public class IssueDrivingLicensePresenter : EditorPresenterBase<IIssueDrivingLicenseView>
{
    private readonly ILicensesService _licensesService;
    private int _localApplicationId;
    private bool _eligible;
    private readonly IApplicationsService _applicationsService;
    private readonly IPersonService _personService;
    private int _personId;

    public IssueDrivingLicensePresenter(IIssueDrivingLicenseView view,
        IApplicationsService applicationsService, IPersonService personService, ILicensesService licensesService,
        AppSession session, INavigationService navigationService)
        : base(view, session, navigationService)
    {
        _applicationsService = applicationsService;
        _licensesService = licensesService;
        _personService = personService;
        View.SaveRequested += OnSaveRequested;
        View.ViewPersonRequested += OnViewPersonRequested;
        View.ResetApplication();

        View.HasChangesRequested += View_HasChangesRequested;
    }

    private void View_HasChangesRequested(object? sender, EventArgs e)
    {
        SetDirty(_eligible && !string.IsNullOrWhiteSpace(View.Notes));
    }

    public async Task LoadAsync(int localApplicationId)
    {
        if (IsDisposed || IsSaving) return;
        _eligible = false;
        _localApplicationId = 0;
        _personId = 0;
        SetDirty(false);
        View.ResetApplication();
        if (localApplicationId <= 0)
        {
            ShowLoadError("Select a valid local driving license application.");
            return;
        }

        CancellationToken ct = ResetLoadToken();

        try
        {
            var response = await _applicationsService.GetIssueContextAsync(localApplicationId, ct);
            if (IsDisposed || ct.IsCancellationRequested) return;

            if (!response.IsSuccess || response.Data is null)
            {
                ShowLoadError(response.Error.ToDisplayMessage("Unable to load application information. Go back and try again."));
                return;
            }

            var data = response.Data;
            if (data.LocalId != localApplicationId)
            {
                ShowLoadError("The returned details do not match the selected application.");
                return;
            }

            _personId = data.PersonId;
            View.DisplayApplication(data);

            int passed = data.PassedTestsCount;
            bool eligible = data.IsEligibleToIssue;

            View.DisplayEligibility(eligible,
                eligible ? "All required tests passed" : "Application is not ready for issuance",
                $"{passed} of 3 tests completed · Status: {data.Status}");
            _eligible = eligible;
            _localApplicationId = localApplicationId;
            View.SetIssueAvailability(eligible, eligible ? "Ready to issue the driving license." : "A new application and all 3 passed tests are required.");
        }
        catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
        {
            // Superseded or disposed.
        }
        catch (Exception)
        {
            if (!IsDisposed)
                ShowLoadError("Unable to load application information. Go back and try again.");
        }
    }

    private void ShowLoadError(string message)
    {
        View.DisplayEligibility(false, "Application unavailable", message);
        View.SetIssueAvailability(false, "Go back and try again.");
    }

    private async void OnSaveRequested(object? sender, EventArgs e)
    {
        if (IsDisposed || IsSaving || !_eligible || _localApplicationId <= 0) return;

        View.SetIssueAvailability(false, "Issuing driving license…");
        await RunSavingAsync(async () =>
        {
            try
            {
                var response = await _licensesService.IssueDrivingLicenseAsync(new IssueNewLicenseRequest
                {
                    LocalApplicationId = _localApplicationId,
                    Notes = View.Notes
                });
                if (IsDisposed) return;

                if (!response.IsSuccess || response.Data <= 0)
                {
                    int status = response.Error?.Status ?? 0;
                    if (status <= 0 || status == 408 || status >= 500)
                    {
                        _eligible = false;
                        View.ShowWarning(
                            "Unable to confirm issuance. Return to the applications list and verify status before retrying.");
                    }
                    else
                    {
                        View.ShowError(response.Error.ToDisplayMessage("Unable to issue the driving license."));
                    }
                    return;
                }

                _eligible = false;
                SetDirty(false);
                View.ShowSuccess($"Driving license #{response.Data} issued successfully.");
                _navigationService.ReplaceCurrent<ApplicationsPresenter, IApplicationsView>();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    _eligible = false;
                    View.ShowWarning(
                        "Unable to confirm issuance. Return to the applications list and check its status before trying again.");
                }
            }
        });

        if (!IsDisposed)
            View.SetIssueAvailability(_eligible, _eligible ? "Ready to issue the driving license." : "Return to the applications list to check the updated status.");
    }


    private async void OnViewPersonRequested(object? sender, EventArgs e)
    {
        if (_personId <= 0) return;

        await ShowModalFromApiAsync(
            () => _personService.GetPerson(_personId),
            person => _navigationService.ShowDialog<PersonCardForm>(form => form.DisplayPerson(person)),
            View.ShowError,
            "Unable to load person information.",
            "Unable to load person information. Please try again.");
    }

    protected override void OnDisposing()
    {
        View.SaveRequested -= OnSaveRequested;
        View.ViewPersonRequested -= OnViewPersonRequested;
        View.HasChangesRequested -= View_HasChangesRequested;
    }
}
