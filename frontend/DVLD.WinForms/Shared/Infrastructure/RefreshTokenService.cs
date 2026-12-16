using DVLD.Contracts.Auth;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly AppSession _session;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public event EventHandler? OnSessionExpired;

        public RefreshTokenService(AppSession session, IHttpClientFactory httpClientFactory)
        {
            _session = session;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> RefreshTokenAsync(
            bool forceRefresh = false,
            string? failedAccessToken = null,
            CancellationToken cancellationToken = default)
        {
            if (!_session.CanRefresh)
            {
                HandleSessionExpired();
                return false;
            }

            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                // Double-check: If another concurrent call already refreshed while waiting on the lock
                if (!forceRefresh && !_session.IsAccessTokenExpired && !string.IsNullOrEmpty(_session.CurrentToken))
                {
                    return true;
                }

                if (forceRefresh &&
                    !string.IsNullOrEmpty(failedAccessToken) &&
                    !string.IsNullOrEmpty(_session.CurrentToken) &&
                    !string.Equals(_session.CurrentToken, failedAccessToken, StringComparison.Ordinal))
                {
                    return true;
                }

                var httpClient = _httpClientFactory.CreateClient("AuthClient");
                if (httpClient.BaseAddress == null)
                {
                    httpClient.BaseAddress = new Uri(ApiClient.BaseUrl);
                }

                var request = new RefreshTokenRequest(_session.RefreshToken);
                using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "auth/refresh")
                {
                    Content = JsonContent.Create(request)
                };

                using var response = await httpClient.SendAsync(requestMessage, cancellationToken);
                _session.ReportApiConnection(true);

                if (!response.IsSuccessStatusCode)
                {
                    if ((int)response.StatusCode >= 500 || response.StatusCode == HttpStatusCode.RequestTimeout)
                    {
                        return false;
                    }

                    HandleSessionExpired();
                    return false;
                }

                var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(
                    ApiClient.JsonOptions,
                    cancellationToken);

                if (tokenResponse == null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                {
                    HandleSessionExpired();
                    return false;
                }

                _session.UpdateTokens(tokenResponse);
                return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                _session.ReportApiConnection(false);
                return false;
            }
            catch (TaskCanceledException)
            {
                _session.ReportApiConnection(false);
                return false;
            }
            catch (TimeoutRejectedException)
            {
                _session.ReportApiConnection(false);
                return false;
            }
            catch (BrokenCircuitException)
            {
                _session.ReportApiConnection(false);
                return false;
            }
            catch
            {
                HandleSessionExpired();
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private void HandleSessionExpired()
        {
            _session.Logout();
            OnSessionExpired?.Invoke(this, EventArgs.Empty);
        }
    }
}
