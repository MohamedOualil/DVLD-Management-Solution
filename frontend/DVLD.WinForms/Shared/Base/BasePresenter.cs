#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class BasePresenter<TView> : IDisposable where TView : class
    {
        private CancellationTokenSource? _loadCts;
        private bool _isModalBusy;
        private bool _tracksDirty;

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

        protected void SetDirty(bool isDirty)
        {
            if (IsDisposed)
                return;

            _tracksDirty = true;
            _navigationService.HasChanges = isDirty;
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
                if (IsDisposed || response.IsCancelled)
                    return;

                setLoading?.Invoke(false);

                if (response.IsSuccess && response.Data is not null)
                    showDialog(response.Data);
                else
                    showError(response.GetErrorMessage(fallbackError, networkError));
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

        public virtual void Dispose()
        {
            if (IsDisposed)
                return;

            if (_tracksDirty)
                _navigationService.HasChanges = false;

            IsDisposed = true;
            CancelAndDisposeLoadToken();
            OnDisposing();
        }

        protected virtual void OnDisposing() { }
    }
}
