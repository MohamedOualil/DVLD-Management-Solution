#nullable enable
namespace DVLD.WinForms.Shared.Notifications
{
    public interface INotificationService
    {
        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowWarning(string message);
    }
}
