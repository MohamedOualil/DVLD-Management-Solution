using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public interface IRefreshTokenService
    {
        Task<bool> RefreshTokenAsync(
            bool forceRefresh = false,
            string? failedAccessToken = null,
            CancellationToken cancellationToken = default);
        event EventHandler? OnSessionExpired;
    }
}
