#nullable enable
using DVLD.WinForms.Shared.Validation;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    /// <summary>
    /// Attaches inline validation styling, inline error captions, tooltips, and
    /// auto-clear-on-edit behavior to form input controls.
    /// </summary>
    public sealed class FormFieldErrorHelper : IDisposable
    {
        private static readonly Color ErrorBorderColor = Color.FromArgb(220, 38, 38);
        private static readonly Color ErrorHoverBorderColor = Color.FromArgb(185, 28, 28);
        private static readonly Color ErrorFillColor = Color.FromArgb(254, 242, 242);
        private static readonly Color ErrorTextColor = UITheme.DangerText;
        private static readonly Font ErrorLabelFont = new("Segoe UI", 7.25F);

        private sealed class FieldEntry
        {
            public required string FieldKey { get; init; }
            public required Control Control { get; init; }
            public required Label ErrorLabel { get; init; }
            public required Action ApplyErrorStyle { get; init; }
            public required Action RestoreStyle { get; init; }
            public Action? Unsubscribe { get; set; }
            public string? CurrentMessage { get; set; }
            public bool HasError { get; set; }
        }

        private readonly List<FieldEntry> _entries = new();
        private readonly Dictionary<string, FieldEntry> _fields = new(StringComparer.OrdinalIgnoreCase);
        private readonly ToolTip _toolTip = new()
        {
            AutoPopDelay = 7000,
            InitialDelay = 250,
            ReshowDelay = 100
        };
        private readonly Action<int>? _onRemainingErrorsChanged;
        private int _activeErrorCount;
        private bool _disposed;

        public FormFieldErrorHelper(Action<int>? onRemainingErrorsChanged = null)
        {
            _onRemainingErrorsChanged = onRemainingErrorsChanged;
        }

        public int ErrorCount => _activeErrorCount;

        public static string FormatRemainingMessage(int remainingCount, string actionVerb = "saving") =>
            FormErrorSet.FormatRemainingMessage(remainingCount, actionVerb);

        public bool HasField(string fieldKey) =>
            !string.IsNullOrWhiteSpace(fieldKey) && _fields.ContainsKey(fieldKey);

        public void Register(
            string fieldKey,
            Control control,
            Label? customErrorLabel = null,
            params string[] aliases)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fieldKey);
            ArgumentNullException.ThrowIfNull(control);

            Label errorLabel;
            Action? labelUnsubscribe = null;
            if (customErrorLabel is not null)
            {
                errorLabel = customErrorLabel;
            }
            else
            {
                (errorLabel, labelUnsubscribe) = CreateInlineErrorLabel(control);
            }

            (Action applyErrorStyle, Action restoreStyle) = CreateStyleActions(control);

            var entry = new FieldEntry
            {
                FieldKey = fieldKey,
                Control = control,
                ErrorLabel = errorLabel,
                ApplyErrorStyle = applyErrorStyle,
                RestoreStyle = restoreStyle
            };

            Action autoClearUnsubscribe = WireAutoClear(entry);
            entry.Unsubscribe = labelUnsubscribe is null
                ? autoClearUnsubscribe
                : () =>
                {
                    labelUnsubscribe();
                    autoClearUnsubscribe();
                };

            _entries.Add(entry);
            _fields[fieldKey] = entry;

            if (aliases is { Length: > 0 })
            {
                foreach (string alias in aliases)
                {
                    if (!string.IsNullOrWhiteSpace(alias))
                        _fields[alias] = entry;
                }
            }
        }

        public void SetError(string fieldKey, string message, bool focusControl = false)
        {
            if (!_fields.TryGetValue(fieldKey, out FieldEntry? entry) || string.IsNullOrWhiteSpace(message))
                return;

            if (entry.HasError && string.Equals(entry.CurrentMessage, message, StringComparison.Ordinal))
            {
                if (focusControl && entry.Control.CanFocus)
                    entry.Control.Focus();
                return;
            }

            if (!entry.HasError)
            {
                entry.ApplyErrorStyle();
                entry.HasError = true;
                _activeErrorCount++;
            }

            entry.CurrentMessage = message;
            entry.ErrorLabel.Text = message;
            entry.ErrorLabel.Visible = true;
            _toolTip.SetToolTip(entry.Control, message);
            _toolTip.SetToolTip(entry.ErrorLabel, message);

            if (focusControl && entry.Control.CanFocus)
                entry.Control.Focus();
        }

        public int ShowErrors(IReadOnlyDictionary<string, string> fieldErrors)
        {
            if (fieldErrors is null || fieldErrors.Count == 0)
            {
                ClearAllCore(notify: false);
                return 0;
            }

            List<Control>? suspendedParents = SuspendDistinctParents();
            int applied = 0;
            try
            {
                ClearAllCore(notify: false, suspendParents: false);

                foreach ((string key, string message) in fieldErrors)
                {
                    if (_fields.ContainsKey(key) && !string.IsNullOrWhiteSpace(message))
                    {
                        SetError(key, message);
                        applied++;
                    }
                }
            }
            finally
            {
                ResumeDistinctParents(suspendedParents);
            }

            Control? firstInvalid = null;
            int lowestTabIndex = int.MaxValue;
            foreach (FieldEntry entry in _entries)
            {
                if (entry.HasError && entry.Control.CanFocus && entry.Control.TabIndex < lowestTabIndex)
                {
                    lowestTabIndex = entry.Control.TabIndex;
                    firstInvalid = entry.Control;
                }
            }

            firstInvalid?.Focus();
            return applied;
        }

        public void ClearField(string fieldKey)
        {
            if (!_fields.TryGetValue(fieldKey, out FieldEntry? entry) || !entry.HasError)
                return;

            ClearEntry(entry);
            _onRemainingErrorsChanged?.Invoke(_activeErrorCount);
        }

        public void ClearAll()
        {
            ClearAllCore(notify: true);
        }

        private void ClearAllCore(bool notify, bool suspendParents = true)
        {
            if (_activeErrorCount == 0)
                return;

            List<Control>? suspendedParents = suspendParents && _activeErrorCount > 1
                ? SuspendDistinctParents()
                : null;
            bool hadErrors = false;
            try
            {
                foreach (FieldEntry entry in _entries)
                {
                    if (entry.HasError)
                    {
                        hadErrors = true;
                        ClearEntry(entry);
                    }
                }
            }
            finally
            {
                ResumeDistinctParents(suspendedParents);
            }

            if (notify && hadErrors)
                _onRemainingErrorsChanged?.Invoke(0);
        }

        private void ClearEntry(FieldEntry entry)
        {
            if (entry.HasError)
            {
                entry.HasError = false;
                _activeErrorCount = Math.Max(0, _activeErrorCount - 1);
            }

            entry.CurrentMessage = null;
            entry.RestoreStyle();
            entry.ErrorLabel.Text = string.Empty;
            entry.ErrorLabel.Visible = false;
            _toolTip.SetToolTip(entry.Control, null);
            _toolTip.SetToolTip(entry.ErrorLabel, null);
        }

        private List<Control>? SuspendDistinctParents()
        {
            List<Control>? parents = null;
            foreach (FieldEntry entry in _entries)
            {
                Control? parent = entry.Control.Parent;
                if (parent is null || parent.IsDisposed)
                    continue;

                parents ??= new List<Control>(4);
                if (!parents.Contains(parent))
                {
                    parents.Add(parent);
                    parent.SuspendLayout();
                }
            }

            return parents;
        }

        private static void ResumeDistinctParents(List<Control>? parents)
        {
            if (parents is null)
                return;

            for (int i = parents.Count - 1; i >= 0; i--)
            {
                Control parent = parents[i];
                if (!parent.IsDisposed)
                    parent.ResumeLayout(performLayout: false);
            }
        }

        private Action WireAutoClear(FieldEntry entry)
        {
            EventHandler clearHandler = (_, _) => ClearField(entry.FieldKey);

            switch (entry.Control)
            {
                case Guna2TextBox tb:
                    tb.TextChanged += clearHandler;
                    return () => tb.TextChanged -= clearHandler;
                case Guna2DateTimePicker dtp:
                    dtp.ValueChanged += clearHandler;
                    return () => dtp.ValueChanged -= clearHandler;
                case Guna2ComboBox cmb:
                    cmb.SelectedIndexChanged += clearHandler;
                    return () => cmb.SelectedIndexChanged -= clearHandler;
                case TextBoxBase tbBase:
                    tbBase.TextChanged += clearHandler;
                    return () => tbBase.TextChanged -= clearHandler;
                default:
                    return static () => { };
            }
        }

        private static (Label Label, Action Unsubscribe) CreateInlineErrorLabel(Control control)
        {
            Control parent = control.Parent ?? throw new InvalidOperationException("Control must have a parent to host inline error labels.");
            var label = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Font = ErrorLabelFont,
                ForeColor = ErrorTextColor,
                Location = new Point(control.Left + 2, control.Bottom + 2),
                Name = $"lblError_{control.Name}",
                Size = new Size(Math.Max(40, control.Width - 2), 14),
                UseMnemonic = false,
                Visible = false
            };

            parent.Controls.Add(label);
            label.BringToFront();

            void RepositionLabel(object? _, EventArgs __)
            {
                if (control.IsDisposed || label.IsDisposed)
                    return;

                label.Location = new Point(control.Left + 2, control.Bottom + 2);
                label.Size = new Size(Math.Max(40, control.Width - 2), 14);
            }

            control.LocationChanged += RepositionLabel;
            control.SizeChanged += RepositionLabel;

            return (label, () =>
            {
                control.LocationChanged -= RepositionLabel;
                control.SizeChanged -= RepositionLabel;
            });
        }

        private static (Action ApplyError, Action Restore) CreateStyleActions(Control control)
        {
            switch (control)
            {
                case Guna2TextBox tb:
                {
                    Color border = tb.BorderColor;
                    Color fill = tb.FillColor;
                    Color hoverBorder = tb.HoverState.BorderColor;
                    Color focusedBorder = tb.FocusedState.BorderColor;
                    Color focusedFill = tb.FocusedState.FillColor;

                    return (
                        () =>
                        {
                            tb.BorderColor = ErrorBorderColor;
                            tb.FillColor = ErrorFillColor;
                            tb.HoverState.BorderColor = ErrorHoverBorderColor;
                            tb.FocusedState.BorderColor = ErrorBorderColor;
                            tb.FocusedState.FillColor = Color.White;
                        },
                        () =>
                        {
                            tb.BorderColor = border;
                            tb.FillColor = fill;
                            tb.HoverState.BorderColor = hoverBorder;
                            tb.FocusedState.BorderColor = focusedBorder;
                            tb.FocusedState.FillColor = focusedFill;
                        });
                }
                case Guna2ComboBox cmb:
                {
                    Color border = cmb.BorderColor;
                    Color fill = cmb.FillColor;
                    Color hoverBorder = cmb.HoverState.BorderColor;
                    Color focusedBorder = cmb.FocusedState.BorderColor;
                    Color focusedColor = cmb.FocusedColor;

                    return (
                        () =>
                        {
                            cmb.BorderColor = ErrorBorderColor;
                            cmb.FillColor = ErrorFillColor;
                            cmb.HoverState.BorderColor = ErrorHoverBorderColor;
                            cmb.FocusedState.BorderColor = ErrorBorderColor;
                            cmb.FocusedColor = ErrorBorderColor;
                        },
                        () =>
                        {
                            cmb.BorderColor = border;
                            cmb.FillColor = fill;
                            cmb.HoverState.BorderColor = hoverBorder;
                            cmb.FocusedState.BorderColor = focusedBorder;
                            cmb.FocusedColor = focusedColor;
                        });
                }
                case Guna2DateTimePicker dtp:
                {
                    Color border = dtp.BorderColor;
                    Color fill = dtp.FillColor;
                    Color hoverBorder = dtp.HoverState.BorderColor;
                    Color focusedColor = dtp.FocusedColor;

                    return (
                        () =>
                        {
                            dtp.BorderColor = ErrorBorderColor;
                            dtp.FillColor = ErrorFillColor;
                            dtp.HoverState.BorderColor = ErrorHoverBorderColor;
                            dtp.FocusedColor = ErrorBorderColor;
                        },
                        () =>
                        {
                            dtp.BorderColor = border;
                            dtp.FillColor = fill;
                            dtp.HoverState.BorderColor = hoverBorder;
                            dtp.FocusedColor = focusedColor;
                        });
                }
                case Guna2Panel panel:
                {
                    Color border = panel.BorderColor;
                    Color fill = panel.FillColor;

                    return (
                        () =>
                        {
                            panel.BorderColor = ErrorBorderColor;
                            panel.FillColor = ErrorFillColor;
                        },
                        () =>
                        {
                            panel.BorderColor = border;
                            panel.FillColor = fill;
                        });
                }
                default:
                    return (static () => { }, static () => { });
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            foreach (FieldEntry entry in _entries)
                entry.Unsubscribe?.Invoke();

            _toolTip.Dispose();
        }
    }
}
