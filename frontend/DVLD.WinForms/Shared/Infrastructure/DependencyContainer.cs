using DVLD.WinForms.Features.Administration;
using DVLD.WinForms.Features.Administration.AuditLogs;
using DVLD.WinForms.Features.Administration.ServiceFees;
using DVLD.WinForms.Features.Administration.Users;
using DVLD.WinForms.Features.Applications;
using DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication;
using DVLD.WinForms.Features.Applications.DetainedLicenses;
using DVLD.WinForms.Features.Applications.Detail;
using DVLD.WinForms.Features.Applications.InternationalLicenses;
using DVLD.WinForms.Features.Applications.IssueDrivingLicense;
using DVLD.WinForms.Features.Applications.LocalApplications;
using DVLD.WinForms.Features.Auth;
using DVLD.WinForms.Features.Drivers;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Licenses.DetainRelease;
using DVLD.WinForms.Features.Licenses.InternationalPermit;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Features.Licenses.RenewLicense;
using DVLD.WinForms.Features.Licenses.ReplaceLicense;
using DVLD.WinForms.Features.Dashboard;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Features.Persons.ManagePeople;
using DVLD.WinForms.Features.Persons.SelectPerson;
using DVLD.WinForms.Features.Settings;
using DVLD.WinForms.Features.Tests;
using DVLD.WinForms.Features.Tests.ScheduleTest;
using DVLD.WinForms.Features.Tests.RecordTestResult;
using DVLD.Contracts.Auth;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Validation;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments;
using DVLD.WinForms.Shared.Notifications;
using DVLD.WinForms.Shared.Validation;
using DVLD.WinForms.Shared.Validation.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http.Resilience;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public static class DependencyContainer
    {
        public static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<AppSession>();
            services.AddSingleton<INavigationService, NavigationService>();

            services.AddHttpClient("AuthClient", client =>
            {
                client.BaseAddress = new Uri(ApiClient.BaseUrl);
            })
            .AddStandardResilienceHandler(ConfigureResilience);

            services.AddSingleton<IRefreshTokenService>(sp =>
            {
                var session = sp.GetRequiredService<AppSession>();
                var factory = sp.GetRequiredService<IHttpClientFactory>();
                return new RefreshTokenService(session, factory);
            });

            services.AddHttpClient<IApiClient, ApiClient>(client =>
            {
                client.BaseAddress = new Uri(ApiClient.BaseUrl);
            })
            .AddStandardResilienceHandler(ConfigureResilience);
            services.AddTransient<IReferenceDataService, ReferenceDataService>();

            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IDashboardService, DashboardService>();
            services.AddTransient<IRememberMeService, RememberMeService>();
            services.AddTransient<IApplicationsService, ApplicationsService>();
            services.AddTransient<ILicensesService, LicensesService>();
            services.AddTransient<IPersonService, PersonService>();
            services.AddTransient<ITestAppointmentsService, TestAppointmentsService>();
            services.AddTransient<ITestService, TestService>();
            services.AddTransient<IDriversService, DriversService>();
            services.AddTransient<IAdministrationService, AdministrationService>();

            services.AddTransient<ILoginView, LoginForm>();
            services.AddTransient<LoginPresenter>();
            services.AddScoped<ApplicationsPresenter>();
            services.AddScoped<LocalApplicationsPresenter>();
            services.AddScoped<InternationalLicensesPresenter>();
            services.AddScoped<DetainedLicensesPresenter>();

            services.AddTransient<IAdminDashboardView, AdminDashboardForm>();
            services.AddTransient<AdminDashboardPresenter>();

            services.AddScoped<IApplicationsView, ApplicationsControl>();
            services.AddScoped<ILocalApplicationsTabView>(sp => sp.GetRequiredService<IApplicationsView>().LocalApplicationsView);
            services.AddScoped<IInternationalLicensesTabView>(sp => sp.GetRequiredService<IApplicationsView>().InternationalLicensesView);
            services.AddScoped<IDetainedLicensesTabView>(sp => sp.GetRequiredService<IApplicationsView>().DetainedLicensesView);

            services.AddTransient<IApplicationDetailView, ApplicationDetailControl>();
            services.AddTransient<ApplicationDetailPresenter>();
            services.AddTransient<IIssueDrivingLicenseView, IssueDrivingLicenseControl>();
            services.AddTransient<IssueDrivingLicensePresenter>();

            services.AddTransient<ISelectPersonView, SelectPersonControl>();
            services.AddTransient<SelectPersonPresenter>();

            services.AddTransient<INewLocalDrivingLicenseView, NewLocalDrivingLicenseControl>();
            services.AddTransient<NewLocalDrivingLicensePresenter>();

            services.AddTransient<IListTestAppointmentsView, ListTestAppointmentsControl>();
            services.AddTransient<ListTestAppointmentsPresenter>();
            services.AddTransient<IManageTestAppointmentsView, ManageTestAppointmentsControl>();
            services.AddTransient<ManageTestAppointmentsPresenter>();

            services.AddTransient<IScheduleTestView, ScheduleTestControl>();
            services.AddTransient<ScheduleTestPresenter>();
            services.AddTransient<IRecordTestResultView, RecordTestResultControl>();
            services.AddTransient<RecordTestResultPresenter>();

            services.AddTransient<ISettingsService, SettingsService>();
            services.AddTransient<ISettingsView, SettingsControl>();
            services.AddTransient<SettingsPresenter>();

            services.AddTransient<IDashboardView, DashboardControl>();
            services.AddTransient<DashboardPresenter>();

            services.AddTransient<IRenewLicenseView, RenewLicenseControl>();
            services.AddTransient<RenewLicensePresenter>();
            services.AddTransient<IReplaceLicenseView, ReplaceLicenseControl>();
            services.AddTransient<ReplaceLicensePresenter>();
            services.AddTransient<IDetainReleaseLicenseView, DetainReleaseLicenseControl>();
            services.AddTransient<DetainReleaseLicensePresenter>();
            services.AddTransient<IInternationalPermitView, InternationalPermitControl>();
            services.AddTransient<InternationalPermitPresenter>();
            services.AddTransient<ILicenseHistoryView, LicenseHistoryControl>();
            services.AddTransient<LicenseHistoryPresenter>();

            services.AddTransient<IPeopleView, PeopleControl>();
            services.AddTransient<PeoplePresenter>();
            services.AddTransient<IPersonEditorView, PersonEditorForm>();
            services.AddTransient<PersonEditorPresenter>();

            services.AddTransient<IDriversView, DriversControl>();
            services.AddTransient<DriversPresenter>();

            services.AddTransient<IUsersView, UsersControl>();
            services.AddTransient<UsersPresenter>();
            services.AddTransient<IUserEditorView, UserEditorForm>();
            services.AddTransient<UserEditorPresenter>();
            services.AddTransient<IServiceFeesView, ServiceFeesControl>();
            services.AddTransient<ServiceFeesPresenter>();
            services.AddTransient<IAuditLogsView, AuditLogsControl>();
            services.AddTransient<AuditLogsPresenter>();

            services.AddTransient<PersonCardForm>();
            services.AddTransient<LicenseCardForm>();

            RegisterValidators(services);
            RegisterFeedback(services);

            return services.BuildServiceProvider();
        }

        private static void RegisterFeedback(IServiceCollection services)
        {
            services.AddSingleton<INotificationService, ToastNotificationService>();
            services.AddSingleton<IFormFeedback, FormFeedback>();
        }

        private static void RegisterValidators(IServiceCollection services)
        {
            services.AddSingleton<IValidationService, ValidationService>();

            services.AddSingleton<IValidator<LoginRequest>, LoginRequestValidator>();
            services.AddSingleton<IValidator<CreatePersonRequest>, CreatePersonRequestValidator>();
            services.AddSingleton<IValidator<UpdatePersonRequest>, UpdatePersonRequestValidator>();
            services.AddSingleton<IValidator<PasswordConfirmationInput>, PasswordConfirmationValidator>();
            services.AddSingleton<IValidator<PhotoFileInput>, PhotoFileValidator>();
            services.AddSingleton<IValidator<ServiceFeeData>, ServiceFeeValidator>();
            services.AddSingleton<IValidator<UserPersonLookupData>, UserPersonLookupValidator>();
            services.AddSingleton<IValidator<UserEditorCreateData>, UserEditorCreateValidator>();
            services.AddSingleton<IValidator<UserEditorEditData>, UserEditorEditValidator>();
            services.AddSingleton<IValidator<NewLocalDrivingLicenseData>, NewLocalDrivingLicenseValidator>();
            services.AddSingleton<IValidator<ApplicationDetailEditData>, ApplicationDetailValidator>();
            services.AddSingleton<IValidator<LicenseLookupSearchData>, LicenseLookupSearchValidator>();
            services.AddSingleton<IValidator<DetainLicenseData>, DetainLicenseValidator>();
            services.AddSingleton<IValidator<SelectPersonQueryData>, SelectPersonValidator>();
            services.AddSingleton<IValidator<OperatorProfileData>, ProfileSettingsValidator>();
            services.AddSingleton<IValidator<RecordTestResultData>, RecordTestResultValidator>();
            services.AddSingleton<IValidator<ScheduleTestData>, ScheduleTestValidator>();
        }

        private static void ConfigureResilience(HttpStandardResilienceOptions options)
        {
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(15);
            options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(45);
            options.Retry.MaxRetryAttempts = 2;
            options.Retry.Delay = TimeSpan.FromMilliseconds(500);
            options.Retry.UseJitter = true;

            var defaultShouldHandle = options.Retry.ShouldHandle;
            options.Retry.ShouldHandle = args =>
            {
                HttpMethod? method = args.Context.GetRequestMessage()?.Method ?? args.Outcome.Result?.RequestMessage?.Method;
                if (method is not null &&
                    method != HttpMethod.Get &&
                    method != HttpMethod.Head &&
                    method != HttpMethod.Options)
                {
                    return ValueTask.FromResult(false);
                }

                return defaultShouldHandle(args);
            };
        }
    }
}
