#nullable enable
using System;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Notifications
{
    public sealed class ToastNotificationService : INotificationService
    {
        private readonly Func<Control?> _hostProvider;

        public ToastNotificationService(Func<Control?>? hostProvider = null)
        {
            _hostProvider = hostProvider ?? ResolveDefaultHost;
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(_hostProvider(), message);

        public void ShowError(string message) => Notifier.ShowError(_hostProvider(), message);

        public void ShowWarning(string message) => Notifier.ShowWarning(_hostProvider(), message);

        private static Control? ResolveDefaultHost() =>
            Form.ActiveForm ??
            Application.OpenForms.Cast<Form>().LastOrDefault(form => form.Visible && !form.IsDisposed);
    }
}
