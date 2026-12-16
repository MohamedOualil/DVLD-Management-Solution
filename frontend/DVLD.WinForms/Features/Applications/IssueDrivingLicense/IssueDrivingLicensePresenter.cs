using DVLD.Contracts.Licenses;
using DVLD.Contracts.LocalLicenseApplications;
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

public class IssueDrivingLicensePresenter : BasePresenter<IIssueDrivingLicenseView>
{
    private readonly ILicensesService _licensesService;
    private readonly IApplicationsService _applicationsService;
    private readonly IPersonService _personService;
    private int _localApplicationId;
    private int _personId;
    private bool _eligible;
    private bool _isSaving;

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
        if (IsDisposed || _isSaving) return;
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

        ApiResponse<IssueDrivingLicenseScreenResponse> response = await _applicationsService.GetIssueContextAsync(localApplicationId, ct);
        if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested)
            return;

        if (!response.IsSuccess || response.Data is null)
        {
            ShowLoadError(response.GetErrorMessage("Unable to load application information. Go back and try again."));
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

    private void ShowLoadError(string message)
    {
        View.DisplayEligibility(false, "Application unavailable", message);
        View.SetIssueAvailability(false, "Go back and try again.");
    }

    private async void OnSaveRequested(object? sender, EventArgs e)
    {
        if (IsDisposed || _isSaving || !_eligible || _localApplicationId <= 0) return;

        _isSaving = true;
        View.SetIssueAvailability(false, "Issuing driving license…");

        ApiResponse<int> response = await _licensesService.IssueDrivingLicenseAsync(new IssueNewLicenseRequest
        {
            LocalApplicationId = _localApplicationId,
            Notes = View.Notes
        });

        if (IsDisposed)
            return;

        _isSaving = false;

        if (response.IsUncertain || (response.IsSuccess && response.Data <= 0))
        {
            _eligible = false;
            View.ShowWarning("Unable to confirm issuance. Return to the applications list and verify status before retrying.");
            View.SetIssueAvailability(false, "Return to the applications list to check the updated status.");
            return;
        }

        if (!response.IsSuccess)
        {
            View.ShowError(response.GetErrorMessage("Unable to issue the driving license."));
            View.SetIssueAvailability(true, "Ready to issue the driving license.");
            return;
        }

        _eligible = false;
        SetDirty(false);
        View.ShowSuccess($"Driving license #{response.Data} issued successfully.");
        _navigationService.ReplaceCurrent<ApplicationsPresenter, IApplicationsView>();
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
