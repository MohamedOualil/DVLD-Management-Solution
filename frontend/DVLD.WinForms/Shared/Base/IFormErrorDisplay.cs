#nullable enable
using DVLD.WinForms.Shared.Validation;

namespace DVLD.WinForms.Shared.Base
{
    public interface IFormErrorDisplay
    {
        void ApplyErrors(FormErrorSet errors, string actionVerb = "saving");
        void ShowFieldError(string fieldKey, string message);
        void ClearFieldError(string fieldKey);
        void ShowGlobalError(string message);
        void ShowFeedback(string message, bool isError);
        void ClearErrors();
    }
}
