using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.Detail
{
    public interface IApplicationDetailView
    {
        event EventHandler? EditRequested;
        event EventHandler? CancelEditRequested;
        event EventHandler? CancelApplicationRequested;
        event EventHandler? SaveRequested;

        event EventHandler? ShowLicenseRequested;

        void LoadPersonInfo(PersonResponse personDto);
        void LoadTestRoadmap(TestRoadmapResponse testResultsRoadmapDto);

        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowWarning(string message);
        bool ConfirmCancel(int localApplicationId);
        void SetLoading(bool isLoading);
        void SetLoadedState(bool isLoaded);

        void SetMode(StatusMode mode);
        int ApplicationLicenseClass { set; get; }
        string ApplicationId { set; get; }
        string StatusDate { set; }
        string CreatedBy { set; }
        string ApplicationType { set; }
        string LocalApplicationId { set; get; }
        string Fees { set; }
        ApplicationStatusEnum ApplicationStatus { set; }



    }
}
