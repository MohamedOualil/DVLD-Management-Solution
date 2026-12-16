#nullable enable
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Notifications
{
    /// <summary>
    /// Simple static helper to show success, error, and warning notifications on any Form.
    /// </summary>
    public static class Notifier
    {
        // Modern soft surface, border, accent, and title colours for each status type.
        private static readonly Color SuccessAccent = Color.FromArgb(22, 163, 74);
        private static readonly Color SuccessFill = Color.FromArgb(240, 253, 244);
        private static readonly Color SuccessBorder = Color.FromArgb(134, 239, 172);
        private static readonly Color SuccessTitle = Color.FromArgb(20, 83, 45);

        private static readonly Color ErrorAccent = Color.FromArgb(220, 38, 38);
        private static readonly Color ErrorFill = Color.FromArgb(254, 242, 242);
        private static readonly Color ErrorBorder = Color.FromArgb(252, 165, 165);
        private static readonly Color ErrorTitle = Color.FromArgb(127, 29, 29);

        private static readonly Color WarningAccent = Color.FromArgb(234, 88, 12);
        private static readonly Color WarningFill = Color.FromArgb(255, 247, 237);
        private static readonly Color WarningBorder = Color.FromArgb(253, 186, 116);
        private static readonly Color WarningTitle = Color.FromArgb(124, 45, 18);

        /// <summary>
        /// Shows a green success notification in the top-right corner of the form hosting <paramref name="control"/>.
        /// </summary>
        public static void ShowSuccess(Control? control, string message)
        {
            if (ResolveForm(control) is { } form)
                ShowSuccess(form, message);
        }

        /// <summary>
        /// Shows a green success notification in the top-right corner of the form.
        /// </summary>
        public static void ShowSuccess(Form form, string message) =>
            Show(form, message, "Success", SuccessAccent, SuccessFill, SuccessBorder, SuccessTitle, "✓");

        /// <summary>
        /// Shows a red error notification in the top-right corner of the form hosting <paramref name="control"/>.
        /// </summary>
        public static void ShowError(Control? control, string message)
        {
            if (ResolveForm(control) is { } form)
                ShowError(form, message);
        }

        /// <summary>
        /// Shows a red error notification in the top-right corner of the form.
        /// </summary>
        public static void ShowError(Form form, string message) =>
            Show(form, message, "Error", ErrorAccent, ErrorFill, ErrorBorder, ErrorTitle, "✕");

        /// <summary>
        /// Shows an orange warning notification in the top-right corner of the form hosting <paramref name="control"/>.
        /// </summary>
        public static void ShowWarning(Control? control, string message)
        {
            if (ResolveForm(control) is { } form)
                ShowWarning(form, message);
        }

        /// <summary>
        /// Shows an orange warning notification in the top-right corner of the form.
        /// </summary>
        public static void ShowWarning(Form form, string message) =>
            Show(form, message, "Warning", WarningAccent, WarningFill, WarningBorder, WarningTitle, "!");

        private static Form? ResolveForm(Control? control) =>
            control as Form ?? control?.FindForm();

        private static void Show(
            Form form,
            string message,
            string title,
            Color accentColor,
            Color cardFillColor,
            Color borderColor,
            Color titleColor,
            string iconSymbol)
        {
            if (form is null || form.IsDisposed || string.IsNullOrWhiteSpace(message))
                return;

            // Ensure UI updates always run on the Form's UI thread.
            if (form.InvokeRequired)
            {
                form.BeginInvoke(() => Show(form, message, title, accentColor, cardFillColor, borderColor, titleColor, iconSymbol));
                return;
            }

            // Reuse an existing NotificationControl on the form, or create one the first time.
            var notification = form.Controls.OfType<NotificationControl>().FirstOrDefault();
            if (notification is null)
            {
                notification = new NotificationControl { Visible = false };
                form.Controls.Add(notification);
            }

            // Keep pinned to the top-right corner with a 16 px margin.
            notification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            notification.Location = new Point(
                System.Math.Max(16, form.ClientSize.Width - notification.Width - 16),
                16);

            notification.ShowMessage(message, title, accentColor, cardFillColor, borderColor, titleColor, iconSymbol);
        }
    }
}
