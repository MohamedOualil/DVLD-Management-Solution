#nullable enable

namespace DVLD.WinForms.Shared.Validation
{
    public interface IValidationService
    {
        FormErrorSet Validate<TModel>(TModel model, string fallbackMessage = "Please review the form and try again.");
    }
}
