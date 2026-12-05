#nullable enable
using DVLD.WinForms.Shared.Validation;

namespace DVLD.WinForms.Shared.Base
{
    public interface IFormErrorDisplay
    {
        bool HasGlobalErrorDisplay { get; }
        void ApplyErrors(FormErrorSet errors);
        void ShowFieldError(string fieldKey, string message);
        void ClearFieldError(string fieldKey);
        void ShowGlobalError(string message);
        void ClearErrors();
    }
}
