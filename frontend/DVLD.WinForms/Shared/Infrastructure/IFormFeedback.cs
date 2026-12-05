#nullable enable
using DVLD.WinForms.Shared.Base;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public interface IFormFeedback
    {
        bool Validate<TModel>(TModel model, IFormErrorDisplay errorDisplay, bool clearErrors = true);
        bool Validate<TModel>(TModel model, out string errorMessage);
        void ShowApiError(ApiResponse response, IFormErrorDisplay errorDisplay, string fallbackError, string? networkError = null);
    }
}
