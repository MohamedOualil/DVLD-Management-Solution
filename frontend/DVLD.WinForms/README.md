# DVLD WinForms Frontend Layout

This project organizes the DVLD desktop client using **Model-View-Presenter (MVP)** and **feature-first folders**, separating application/presentation decisions from WinForms controls and keeping shared cross-cutting building blocks in one place.

---

## Top-Level Folders

- `Program.cs` — Application entry point. Builds the dependency container and starts the sign-in flow (`LoginPresenter`).
- `Features/` — Feature domains grouped by business area (`Auth`, `Dashboard`, `Persons`, `Drivers`, `Applications`, `Licenses`, `Tests`, `Administration`, `Settings`).
- `Shared/` — Reusable base classes, infrastructure, validation, controls, dialogs, notifications, helpers, enums, and events.
- `Resources/` & `Properties/` — Icons, default images, settings, and embedded resource files.

---

## Inside `Shared/`

Every shared concern has one dedicated folder:

| Folder | What lives here |
| --- | --- |
| `Shared/Base/` | Common MVP base classes and view contracts: `BasePresenter<TView>` (`SetDirty`, `ShowModalFromApiAsync`, `RunActionAsync`), `EditorDialogPresenterBase<TView>`, `PagedListPresenterBase<...>` (`ILoadablePagedListView`), `IEditorDialogView`, `IPagedListView<TItem>`, `IFormErrorDisplay`, and `IValidatableView`. |
| `Shared/Infrastructure/` | API communication (`ApiClient`, `IApiClient`, `ApiResponse`, `ApiFailureKind`, `ApiErrorMapper`, `ErrorResponseExtensions`), session/token management (`AppSession`, `IRefreshTokenService`, `RefreshTokenService`), navigation (`INavigationService`, `NavigationService`), DI wiring (`DependencyContainer`, `ValidationService`), form validation/error bridging (`IFormFeedback`, `FormFeedback`), and reference data (`IReferenceDataService`, `ReferenceDataService`). |
| `Shared/Validation/` | Framework-free validation contracts (`IValidationService`, `FormErrorSet`), shared FluentValidation rule extensions (`ValidationRuleExtensions`), and shared `Validators/` (`PasswordConfirmationValidator`, `PhotoFileValidator`) with zero UI or HTTP dependency. |
| `Shared/Controls/` | Reusable composite controls shared across screens (such as `PageHeaderControl`, `PageActionFooterControl`, `DirectoryFilterBarControl`, `PaginationBarControl`, `LicenseLookupControl`, `ApplicationInfoControl`, `ApplicantBannerControl`, `StatusBannerControl`, `TestResultCard`, `TestRoadmapControl`). |
| `Shared/Helpers/` | Pure UI and formatting helpers with no business logic: `FormErrorComponent`, `FormErrorSinks` (`IGlobalErrorSink`), `FormFieldErrorHelper`, `ScreenStateComponent`, `DecimalInputParser`, `DataGridViewUIHelper`, `SearchDebounceHelper`, `ModalDialogShellHelper`, `PersonPhotoHelper`, `PersonDisplayExtensions`, `LicenseClassItem`, `ComboBoxItem`, `ModernContextMenuRenderer`, `SecurityHelper`, `UITheme`. |
| `Shared/Dialogs/` | Reusable confirmation dialogs (`ConfirmDialog`, `ConfirmDialogForm`, `ConfirmDialogTone`). |
| `Shared/Notifications/` | Toast feedback (`INotificationService`, `ToastNotificationService`, `Notifier`, `NotificationControl`). |
| `Shared/Enums/` & `Shared/Events/` | Shared UI enums (`StatusMode`, `PassedTestEnum`) and event payloads (`ApplicationMenuEventArgs`, `PageModeEventArgs`, `ScheduleTestEventArgs`). |

---

## Inside `Features/`

Each domain folder holds domain-wide API services at its root (`I*Service.cs`, `*Service.cs`) and one subfolder per screen or sub-feature:

- **Domain root (`Features/<Domain>/`)**: Service interface + HTTP implementation, and any domain-wide lookup/base types (for example `Features/Licenses/LicenseLookupPresenterBase.cs`, `ILicenseLookupView.cs`, `LicenseLookupSearchValidator.cs`). Single-screen domains (`Auth`, `Dashboard`, `Drivers`, `Settings`) keep their screen files directly at the domain root.
- **Screen folder (`Features/<Domain>/<Screen>/`)**: Everything needed for one screen in one place:
  - View implementation: `*Form.cs` or `*Control.cs` (+ `.Designer.cs` and `.resx`)
  - View contract: `I*View.cs`
  - Presenter: `*Presenter.cs`
  - Optional input data record and validator: `*Data.cs` and `*Validator.cs`

### Feature Domains

- `Features/Administration/` — System management services plus `AuditLogs/`, `ServiceFees/`, and `Users/` (list + `UserEditorForm`).
- `Features/Applications/` — Application shell tabs (`ApplicationsControl`) plus `AddLocalDrivingLicenseApplication/`, `Detail/`, `DetainedLicenses/`, `InternationalLicenses/`, `IssueDrivingLicense/`, and `LocalApplications/`.
- `Features/Auth/` — Sign-in (`LoginForm`, `LoginPresenter`), `AuthService`, and `RememberMeService`.
- `Features/Dashboard/` — Main shell window (`AdminDashboardForm`, `AdminDashboardPresenter`) and analytics overview (`DashboardControl`, `DashboardPresenter`, `DashboardService`).
- `Features/Drivers/` — Driver directory (`DriversControl`, `DriversPresenter`, `DriversService`).
- `Features/Licenses/` — Shared `LicenseLookupPresenterBase` / `LicensesService` plus `DetainRelease/`, `InternationalPermit/`, `LicenseDetails/`, `LicenseHistory/`, `RenewLicense/`, and `ReplaceLicense/`.
- `Features/Persons/` — `IPersonService` / `PersonService` plus `Detail/` (`PersonCardForm`, `PersonDetailControl`), `ManagePeople/` (list + `PersonEditorForm`), and `SelectPerson/`.
- `Features/Settings/` — Operator profile editing and password management (`SettingsControl`, `ProfileSettingsControl`, `PasswordSecurityControl`, `SettingsPresenter`).
- `Features/Tests/` — Test services plus `Appointments/` (`ListTestAppointments*` and `ManageTestAppointments/`), `RecordTestResult/`, and `ScheduleTest/`.

---

## How Screens Work Together

1. **MVP boundaries**:
   - **Views** (`Form` / `UserControl` implementing `I*View`) only render state, gather raw UI input, show inline/global/toast feedback, and raise user-intent events (`LoadRequested`, `SaveRequested`, `CancelRequested`, `*Requested`). Views do not parse rules or call API services.
   - **Presenters** subscribe to view events, call their API services directly (`ApiClient` catches network/timeout/cancellation exceptions and returns a classified `ApiResponse<T>`), branch linearly on `IsSuccess`/`IsNotFound`/`IsNetworkError`/`IsUncertain`, open dialogs via `INavigationService`, and update the view without referencing WinForms controls directly.
2. **Validation & Error Flow**:
   - Client rules live in DI-registered `FluentValidation` `*Validator` singletons (`Shared/Validation/Validators/` or `<Screen>/*Validator.cs`) with no UI dependencies, resolved by `FormFeedback` through `IValidationService`.
   - Form and lookup presenters inject `IFormFeedback` (`Validate`, `ShowApiError`) to produce immutable `FormErrorSet` results (from `ValidationService` or `ApiErrorMapper`) and apply them atomically to `IValidatableView.Errors` (`IFormErrorDisplay`) or Toast fallback when no global banner exists.
   - Views attach reusable `FormErrorComponent` (backed by `FormFieldErrorHelper` and pluggable `IGlobalErrorSink` strategies) and `ScreenStateComponent` helpers.
3. **Standard Screen Request Sequence**:
   - **Configure** (attach events and dependencies) -> **Load** (`LoadRequested` / `SetLoading(true)` -> direct service `GET`) -> **Populate** (display initial fields/mode) -> **Read Input** -> **Validate** (`IFormFeedback.Validate`) -> **Call API** (`SetSaving(true)` -> direct service command) -> **Handle Outcome** (linearly inspect `ApiResponse` to show errors via `ShowApiError` / banner, show confirmation toast, refresh data, or close with `CloseWithSuccess()` / `CloseWithCancel()`).
