#nullable enable
using DVLD.Contracts.Auth;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class BasePresenter<TView> : IDisposable where TView : class
    {
        private CancellationTokenSource? _loadCts;
        private bool _isModalBusy;

        protected readonly TView View;

        public TView ViewInstance => View;

        protected readonly AppSession _session;
        protected readonly INavigationService _navigationService;
        protected bool IsDisposed { get; private set; }
        protected bool IsActionBusy { get; private set; }

        protected BasePresenter(
            TView view,
            AppSession session,
            INavigationService navigationService)
        {
            View = view;
            _session = session;
            _navigationService = navigationService;
        }

        protected bool TryValidate<TModel>(
            IValidationService validation,
            TModel model,
            IFormErrorDisplay errorDisplay,
            string actionVerb = "saving",
            bool clearExistingErrors = true)
        {
            ArgumentNullException.ThrowIfNull(validation);
            ArgumentNullException.ThrowIfNull(errorDisplay);

            if (clearExistingErrors)
                errorDisplay.ClearErrors();

            FormErrorSet errors = validation.Validate(model);
            if (!errors.HasErrors)
                return true;

            errorDisplay.ApplyErrors(errors, actionVerb);
            return false;
        }

        protected bool TryValidate<TModel>(
            IValidationService validation,
            TModel model,
            string actionVerb = "saving",
            bool clearExistingErrors = true)
        {
            if (View is not IValidatableView validatableView)
                throw new InvalidOperationException($"{typeof(TView).Name} must implement {nameof(IValidatableView)}.");

            return TryValidate(validation, model, validatableView.Errors, actionVerb, clearExistingErrors);
        }

        protected static bool TryValidateMessage<TModel>(
            IValidationService validation,
            TModel model,
            out string errorMessage)
        {
            ArgumentNullException.ThrowIfNull(validation);

            FormErrorSet errors = validation.Validate(model);
            if (!errors.HasErrors)
            {
                errorMessage = string.Empty;
                return true;
            }

            errorMessage = errors.PrimaryMessage ?? errors.FallbackMessage;
            return false;
        }

        protected void ApplyApiError(
            ErrorResponse? error,
            string fallbackMessage,
            IFormErrorDisplay? errorDisplay = null,
            string actionVerb = "saving")
        {
            IFormErrorDisplay? target = errorDisplay ?? (View as IValidatableView)?.Errors;
            if (target is null)
                throw new InvalidOperationException($"{typeof(TView).Name} must implement {nameof(IValidatableView)} or specify {nameof(errorDisplay)}.");

            ValidationErrorDispatcher.Apply(target, error, fallbackMessage, actionVerb);
        }

        protected async Task RunActionAsync(Func<Task> actionAsync)
        {
            if (IsDisposed || IsActionBusy)
                return;

            IsActionBusy = true;
            try
            {
                await actionAsync();
            }
            finally
            {
                IsActionBusy = false;
            }
        }

        protected async Task ShowModalFromApiAsync<TData>(
            Func<Task<ApiResponse<TData>>> fetchAsync,
            Action<TData> showDialog,
            Action<string> showError,
            string fallbackError,
            string? networkError = null,
            Action<bool>? setLoading = null)
        {
            if (IsDisposed || _isModalBusy)
                return;

            _isModalBusy = true;
            setLoading?.Invoke(true);
            try
            {
                ApiResponse<TData> response = await fetchAsync();
                if (IsDisposed)
                    return;

                setLoading?.Invoke(false);
                if (response.IsSuccess && response.Data is not null)
                    showDialog(response.Data);
                else
                    showError(response.Error.ToDisplayMessage(fallbackError));
            }
            catch
            {
                if (!IsDisposed)
                    showError(networkError ?? fallbackError);
            }
            finally
            {
                _isModalBusy = false;
                if (!IsDisposed)
                    setLoading?.Invoke(false);
            }
        }

        protected CancellationToken ResetLoadToken()
        {
            var previous = _loadCts;
            _loadCts = new CancellationTokenSource();
            if (previous is not null)
            {
                try { previous.Cancel(); } catch { }
                previous.Dispose();
            }

            return _loadCts.Token;
        }

        protected void CancelAndDisposeLoadToken()
        {
            var previous = _loadCts;
            _loadCts = null;
            if (previous is not null)
            {
                try { previous.Cancel(); } catch { }
                previous.Dispose();
            }
        }

        protected static bool IsCallerCancellation(Exception ex, CancellationToken ct) =>
            ex is OperationCanceledException && ct.IsCancellationRequested;

        public virtual void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;
            CancelAndDisposeLoadToken();
            OnDisposing();
        }

        protected virtual void OnDisposing() { }
    }
}
