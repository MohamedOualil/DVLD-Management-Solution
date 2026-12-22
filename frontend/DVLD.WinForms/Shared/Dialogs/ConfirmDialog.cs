#nullable enable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Dialogs
{
    public static class ConfirmDialog
    {
        public static bool Confirm(
            IWin32Window? owner,
            string title,
            string message,
            string confirmText = "Confirm",
            string cancelText = "Cancel",
            ConfirmDialogTone tone = ConfirmDialogTone.Info,
            string? detailBadge = null)
        {
            return ShowCore(
                owner,
                title,
                message,
                confirmText,
                cancelText,
                tone,
                detailBadge,
                isAlertOnly: false) == DialogResult.OK;
        }

        public static void Alert(
            IWin32Window? owner,
            string title,
            string message,
            string okText = "OK",
            ConfirmDialogTone tone = ConfirmDialogTone.Info,
            string? detailBadge = null)
        {
            _ = ShowCore(
                owner,
                title,
                message,
                okText,
                cancelText: null,
                tone,
                detailBadge,
                isAlertOnly: true);
        }

        private static DialogResult ShowCore(
            IWin32Window? owner,
            string title,
            string message,
            string confirmText,
            string? cancelText,
            ConfirmDialogTone tone,
            string? detailBadge,
            bool isAlertOnly)
        {
            Form? ownerForm = ResolveOwnerForm(owner);

            using var dialog = new ConfirmDialogForm(
                title,
                message,
                confirmText,
                cancelText,
                tone,
                detailBadge,
                isAlertOnly);

            if (ownerForm is { IsDisposed: false, Visible: true })
            {
                using var backdrop = new Form
                {
                    FormBorderStyle = FormBorderStyle.None,
                    StartPosition = FormStartPosition.Manual,
                    Bounds = ownerForm.Bounds,
                    BackColor = Color.FromArgb(15, 23, 42),
                    Opacity = 0.28,
                    ShowInTaskbar = false,
                    TopMost = ownerForm.TopMost
                };

                backdrop.Show(ownerForm);
                try
                {
                    PositionCentered(dialog, ownerForm);
                    return dialog.ShowDialog(backdrop);
                }
                finally
                {
                    if (!backdrop.IsDisposed)
                        backdrop.Close();
                }
            }

            return owner is not null
                ? dialog.ShowDialog(owner)
                : dialog.ShowDialog();
        }

        private static Form? ResolveOwnerForm(IWin32Window? owner) =>
            owner as Form ?? (owner as Control)?.FindForm() ?? Form.ActiveForm;

        private static void PositionCentered(Form dialog, Form ownerForm)
        {
            Rectangle ownerBounds = ownerForm.Bounds;
            Rectangle workArea = Screen.FromControl(ownerForm).WorkingArea;

            int x = ownerBounds.Left + (ownerBounds.Width - dialog.Width) / 2;
            int y = ownerBounds.Top + (ownerBounds.Height - dialog.Height) / 2;

            x = Math.Clamp(x, workArea.Left + 8, Math.Max(workArea.Left + 8, workArea.Right - dialog.Width - 8));
            y = Math.Clamp(y, workArea.Top + 8, Math.Max(workArea.Top + 8, workArea.Bottom - dialog.Height - 8));

            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Location = new Point(x, y);
        }
    }
}

