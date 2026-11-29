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
    /// with pluggable global-error and feedback sinks.
    /// </summary>
    public sealed class FormErrorComponent : IFormErrorDisplay, IDisposable
    {
        private sealed class SuppressionScope : IDisposable
        {
            private readonly FormErrorComponent _owner;
            private bool _disposed;

            public SuppressionScope(FormErrorComponent owner) => _owner = owner;

            public void Dispose()
            {
                if (_disposed)
                    return;

                _disposed = true;
                _owner._muteDepth = Math.Max(0, _owner._muteDepth - 1);
            }
        }

        private readonly Control _host;
        private readonly string _actionVerb;
        private readonly FormFieldErrorHelper _fieldErrors;

        private IGlobalErrorSink? _globalErrorSink;
        private IFeedbackSink? _feedbackSink;
        private int _muteDepth;
        private bool _disposed;

        public FormErrorComponent(Control host, string actionVerb = "saving")
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _actionVerb = string.IsNullOrWhiteSpace(actionVerb) ? "saving" : actionVerb.Trim();
            _fieldErrors = new FormFieldErrorHelper(OnRemainingFieldErrorsChanged);
            _host.Disposed += OnHostDisposed;
        }

        public int FieldErrorCount => _fieldErrors.ErrorCount;

        public bool HasGlobalError => _globalErrorSink?.IsVisible == true;

        public IDisposable SuppressUpdates()
        {
            _muteDepth++;
            return new SuppressionScope(this);
        }

        public void ClearFieldErrors()
        {
            using (SuppressUpdates())
            {
                _fieldErrors.ClearAll();
            }
        }

        public void ClearGlobalError() => _globalErrorSink?.Clear();

        public FormErrorComponent RegisterField(
            string fieldKey,
            Control control,
            Label? customErrorLabel = null,
            params string[] aliases)
        {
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

        public FormErrorComponent UseFeedbackSink(IFeedbackSink sink)
        {
            _feedbackSink = sink ?? throw new ArgumentNullException(nameof(sink));
            return this;
        }

        public FormErrorComponent UseGlobalErrorPanel(Control panel, Label messageLabel, ToolTip? toolTip = null) =>
            UseGlobalErrorSink(new PanelGlobalErrorSink(panel, messageLabel, toolTip));

        public FormErrorComponent UseStatusBanner(StatusBannerControl banner, string errorTitle, bool hideOnClear = false) =>
            UseGlobalErrorSink(new StatusBannerGlobalErrorSink(banner, errorTitle, hideOnClear));

        public FormErrorComponent UseToastGlobalError() =>
            UseGlobalErrorSink(new ToastGlobalErrorSink(_host));

        public FormErrorComponent UseGlobalErrorHandler(Action<string> showGlobalError, Action? clearGlobalError = null) =>
            UseGlobalErrorSink(new CallbackGlobalErrorSink(showGlobalError, clearGlobalError));

        public FormErrorComponent UseFooter(
            PageActionFooterControl footer,
            Func<string>? defaultHintProvider = null,
            Func<bool>? canSubmitProvider = null,
            Func<bool>? isBusyProvider = null,
            bool resetFooterOnClear = false) =>
            UseFeedbackSink(new PageActionFooterSink(footer, defaultHintProvider, canSubmitProvider, isBusyProvider, resetFooterOnClear));

        public FormErrorComponent UseFeedbackLabel(
            Label feedbackLabel,
            Action<string, bool>? onFeedbackShown = null,
            Action? onAllErrorsCleared = null) =>
            UseFeedbackSink(new FeedbackLabelSink(feedbackLabel, onFeedbackShown, onAllErrorsCleared));

        public void ApplyErrors(FormErrorSet errors, string actionVerb = "saving")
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
            string? singleFieldMessage = null;

            foreach (var (key, message) in errors.FieldErrors)
            {
                if (string.IsNullOrWhiteSpace(message))
                    continue;

                if (_fieldErrors.HasField(key))
                {
                    matchedFields ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    if (matchedFields.TryAdd(key, message))
                        singleFieldMessage ??= message;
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
                _fieldErrors.ShowErrors(matchedFields);

            if (globalErrors.Count > 0)
                ShowGlobalError(string.Join(" • ", globalErrors));

            string footerMessage = FormErrorSet.FormatFooterSummary(
                matchedFields?.Count ?? 0,
                singleFieldMessage,
                globalErrors,
                errors.FallbackMessage,
                actionVerb);

            ShowFeedback(footerMessage, isError: true);
        }

        public void ShowFieldError(string fieldKey, string message) =>
            _fieldErrors.SetError(fieldKey, message, focusControl: true);

        public void ClearFieldError(string fieldKey) =>
            _fieldErrors.ClearField(fieldKey);

        public void ShowGlobalError(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            _feedbackSink?.OnGlobalErrorShown(message);
            _globalErrorSink?.Show(message);
        }

        public void ShowFeedback(string message, bool isError)
        {
            if (_feedbackSink is not null)
            {
                _feedbackSink.ShowFeedback(message, isError);
                return;
            }

            if (isError && _fieldErrors.ErrorCount == 0 && !HasGlobalError)
                ShowGlobalError(message);
        }

        public void ClearErrors()
        {
            using (SuppressUpdates())
            {
                _fieldErrors.ClearAll();
            }

            _globalErrorSink?.Clear();
            _feedbackSink?.Clear(isExplicitClear: true);
        }

        private void OnRemainingFieldErrorsChanged(int remainingCount)
        {
            if (_muteDepth > 0 || _feedbackSink is null || !_feedbackSink.AutoUpdatesRemainingErrors || _feedbackSink.IsBusy)
                return;

            if (remainingCount == 0 && !HasGlobalError)
                _feedbackSink.RestoreDefault();
            else if (remainingCount > 0)
                _feedbackSink.ShowRemainingErrors(remainingCount, _actionVerb);
        }

        private void OnHostDisposed(object? sender, EventArgs e) => Dispose();

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            _host.Disposed -= OnHostDisposed;
            _fieldErrors.Dispose();
        }
    }
}
