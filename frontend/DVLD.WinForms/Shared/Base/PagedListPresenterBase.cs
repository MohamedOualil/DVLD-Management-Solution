#nullable enable
using DVLD.Contracts.Common;
using DVLD.WinForms.Shared;
using System;
using System.Threading;
using System.Threading.Tasks;

using DVLD.WinForms.Shared.Infrastructure;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class PagedListPresenterBase<TView, TItem, TResponse> : BasePresenter<TView>
        where TView : class, IPagedListView<TItem>
    {
        private int _loadVersion;
        private bool _hasLoaded;

        protected PagedListPresenterBase(
            TView view,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            View.PageRequested += OnPageRequested;
            View.SearchOrFilterChanged += OnSearchOrFilterChanged;

            if (View is ILoadablePagedListView<TItem> loadableView)
                loadableView.LoadRequested += OnLoadRequested;
        }

        protected virtual int PageSize => 15;
        protected int CurrentPage { get; private set; } = 1;
        protected int TotalPages { get; private set; } = 1;

        protected virtual string LoadFailedFallbackMessage => "Unable to load records.";
        protected virtual string EndpointErrorMessage => "Unable to reach the server. Please try again.";

        public Task EnsureLoadedAsync() => _hasLoaded ? Task.CompletedTask : LoadPageAsync(1);

        public async Task LoadPageAsync(int? requestedPage = null)
        {
            if (IsDisposed || !CanLoadPage())
                return;

            _hasLoaded = true;
            int pageToLoad = Math.Max(1, requestedPage ?? CurrentPage);
            int loadVersion = ++_loadVersion;
            CancellationToken ct = ResetLoadToken();
            object? filterSnapshot = CaptureFilters();

            View.SetLoading(true);
            try
            {
                var response = await FetchPageAsync(pageToLoad, PageSize, filterSnapshot, ct);
                if (IsDisposed || ct.IsCancellationRequested || loadVersion != _loadVersion)
                    return;

                if (!response.IsSuccess || response.Data is null)
                {
                    HandleLoadFailure(
                        response.Error.ToDisplayMessage(LoadFailedFallbackMessage),
                        isNetworkError: false);
                    return;
                }

                PagedList<TItem> page = ExtractPage(response.Data);
                int availablePages = Math.Max(1, page.TotalPages);
                if (pageToLoad > availablePages)
                {
                    pageToLoad = availablePages;
                    response = await FetchPageAsync(pageToLoad, PageSize, filterSnapshot, ct);
                    if (IsDisposed || ct.IsCancellationRequested || loadVersion != _loadVersion)
                        return;

                    if (!response.IsSuccess || response.Data is null)
                    {
                        HandleLoadFailure(
                            response.Error.ToDisplayMessage(LoadFailedFallbackMessage),
                            isNetworkError: false);
                        return;
                    }

                    page = ExtractPage(response.Data);
                    availablePages = Math.Max(1, page.TotalPages);
                }

                CurrentPage = Math.Clamp(page.PageNumber, 1, availablePages);
                TotalPages = availablePages;
                OnPageLoaded(response.Data, page);
                View.DisplayItems(page.Items);
                View.DisplayPagination(CurrentPage, TotalPages, page.TotalCount);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded by newer load or disposed.
            }
            catch
            {
                if (!IsDisposed && loadVersion == _loadVersion)
                    HandleLoadFailure(EndpointErrorMessage, isNetworkError: true);
            }
            finally
            {
                if (!IsDisposed && loadVersion == _loadVersion && !ct.IsCancellationRequested)
                    View.SetLoading(false);
            }
        }

        protected virtual bool CanLoadPage() => true;

        protected virtual object? CaptureFilters() => View.SearchTerm;

        protected abstract Task<ApiResponse<TResponse>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken);

        protected abstract PagedList<TItem> ExtractPage(TResponse data);

        protected virtual void OnPageLoaded(TResponse data, PagedList<TItem> page) { }

        protected virtual void OnPageCleared() { }

        protected virtual void OnLoadError(string message, bool isNetworkError) => View.ShowError(message);

        private void HandleLoadFailure(string message, bool isNetworkError)
        {
            CurrentPage = 1;
            TotalPages = 1;
            OnPageCleared();
            View.DisplayItems(Array.Empty<TItem>());
            View.DisplayPagination(1, 1, 0);
            OnLoadError(message, isNetworkError);
        }

        private async void OnLoadRequested(object? sender, EventArgs e)
        {
            try
            {
                await LoadPageAsync(1);
            }
            catch
            {
                // Handled inside LoadPageAsync.
            }
        }

        private async void OnSearchOrFilterChanged(object? sender, EventArgs e)
        {
            try
            {
                await LoadPageAsync(1);
            }
            catch
            {
                // Handled inside LoadPageAsync.
            }
        }

        private async void OnPageRequested(object? sender, int pageNumber)
        {
            if (pageNumber < 1 || pageNumber > TotalPages)
                return;

            try
            {
                await LoadPageAsync(pageNumber);
            }
            catch
            {
                // Handled inside LoadPageAsync.
            }
        }

        public sealed override void Dispose()
        {
            if (IsDisposed)
                return;

            ++_loadVersion;

            View.PageRequested -= OnPageRequested;
            View.SearchOrFilterChanged -= OnSearchOrFilterChanged;

            if (View is ILoadablePagedListView<TItem> loadableView)
                loadableView.LoadRequested -= OnLoadRequested;

            base.Dispose();
        }
    }

    public abstract class PagedListPresenterBase<TView, TItem>
        : PagedListPresenterBase<TView, TItem, PagedList<TItem>>
        where TView : class, IPagedListView<TItem>
    {
        protected PagedListPresenterBase(
            TView view,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
        }

        protected sealed override PagedList<TItem> ExtractPage(PagedList<TItem> data) => data;
    }
}
