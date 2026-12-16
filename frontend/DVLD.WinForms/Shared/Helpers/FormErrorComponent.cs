#nullable enable
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    /// <summary>
    /// Reusable WinForms error presentation component that coordinates inline field errors
    /// with a pluggable global-error sink.
    /// </summary>
    public sealed class FormErrorComponent : IFormErrorDisplay, IDisposable
    {
        private readonly Control _host;
        private FormFieldErrorHelper? _fieldErrors;

        private IGlobalErrorSink? _globalErrorSink;
        private bool _disposed;

        public FormErrorComponent(Control host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _host.Disposed += OnHostDisposed;
        }

        public bool HasGlobalErrorDisplay => _globalErrorSink is not null;

        public void ClearFieldErrors() => _fieldErrors?.ClearAll();

        public void ClearGlobalError() => _globalErrorSink?.Clear();

        public FormErrorComponent RegisterField(
            string fieldKey,
            Control control,
            Label? customErrorLabel = null,
            params string[] aliases)
        {
            _fieldErrors ??= new FormFieldErrorHelper();
            _fieldErrors.Register(fieldKey, control, customErrorLabel, aliases);
            return this;
        }

        public FormErrorComponent RegisterFields(params (string Key, Control Control)[] fields)
        {
            if (fields is null)
                return this;

            foreach ((string key, Control control) in fields)
                RegisterField(key, control);

            return this;
        }

        public FormErrorComponent UseGlobalErrorSink(IGlobalErrorSink sink)
        {
            _globalErrorSink = sink ?? throw new ArgumentNullException(nameof(sink));
            return this;
        }

        public FormErrorComponent UseGlobalErrorPanel(Control panel, Label messageLabel, ToolTip? toolTip = null) =>
            UseGlobalErrorSink(new PanelGlobalErrorSink(panel, messageLabel, toolTip));

        public FormErrorComponent UseStatusBanner(StatusBannerControl banner, string errorTitle, bool hideOnClear = false) =>
            UseGlobalErrorSink(new StatusBannerGlobalErrorSink(banner, errorTitle, hideOnClear));

        public void ApplyErrors(FormErrorSet errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            var globalErrors = new List<string>(errors.GlobalErrors.Count);
            HashSet<string>? seenGlobal = null;

            foreach (string error in errors.GlobalErrors)
            {
                if (string.IsNullOrWhiteSpace(error))
                    continue;

                string trimmed = error.Trim();
                seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                if (seenGlobal.Add(trimmed))
                    globalErrors.Add(trimmed);
            }

            Dictionary<string, string>? matchedFields = null;

            foreach (var (key, message) in errors.FieldErrors)
            {
                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (_fieldErrors?.HasField(key) == true)
                {
                    matchedFields ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    matchedFields.TryAdd(key, message);
                }
                else
                {
                    string trimmed = message.Trim();
                    seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                    if (seenGlobal.Add(trimmed))
                        globalErrors.Add(trimmed);
                }
            }

            if (matchedFields is { Count: > 0 })
                _fieldErrors?.ShowErrors(matchedFields);

            if (globalErrors.Count > 0)
                ShowGlobalError(string.Join(" • ", globalErrors));
            else if (matchedFields is null or { Count: 0 } && !string.IsNullOrWhiteSpace(errors.FallbackMessage))
                ShowGlobalError(errors.FallbackMessage);
        }

        public void ShowFieldError(string fieldKey, string message) =>
            _fieldErrors?.SetError(fieldKey, message, focusControl: true);

        public void ClearFieldError(string fieldKey) =>
            _fieldErrors?.ClearField(fieldKey);

        public void ShowGlobalError(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            _globalErrorSink?.Show(message);
        }

        public void ClearErrors()
        {
            _fieldErrors?.ClearAll();
            _globalErrorSink?.Clear();
        }

        private void OnHostDisposed(object? sender, EventArgs e) => Dispose();

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _host.Disposed -= OnHostDisposed;
            _fieldErrors?.Dispose();
        }
    }
}
