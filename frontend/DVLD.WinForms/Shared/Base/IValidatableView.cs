#nullable enable

namespace DVLD.WinForms.Shared.Base
{
    public interface IValidatableView
    {
        IFormErrorDisplay Errors { get; }
    }
}
