#nullable enable
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Shared.Helpers
{
    public sealed class ValidatableSectionAdapter : IFormErrorDisplay
    {
        private readonly FormFieldErrorHelper _fieldErrors;
        private readonly Action<string>? _showGlobalError;
        private readonly Action<string, bool>? _showFeedback;
        private readonly Action? _onClear;

        public ValidatableSectionAdapter(
            FormFieldErrorHelper fieldErrors,
            Action<string>? showGlobalError = null,
            Action<string, bool>? showFeedback = null,
            Action? onClear = null)
        {
            _fieldErrors = fieldErrors ?? throw new ArgumentNullException(nameof(fieldErrors));
            _showGlobalError = showGlobalError;
            _showFeedback = showFeedback;
            _onClear = onClear;
        }

        public bool HasField(string fieldKey) => _fieldErrors.HasField(fieldKey);

        public void ShowFieldErrors(IReadOnlyDictionary<string, string> fieldErrors) =>
            _fieldErrors.ShowErrors(fieldErrors);

        public void ApplyErrors(FormErrorSet errors, string actionVerb = "saving")
        {
            ArgumentNullException.ThrowIfNull(errors);

            var globalErrors = new List<string>(errors.GlobalErrors);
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
                    globalErrors.Add(message);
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
            _fieldErrors.SetError(fieldKey, message);

        public void ClearFieldError(string fieldKey) =>
            _fieldErrors.ClearField(fieldKey);

        public void ShowGlobalError(string message) =>
            _showGlobalError?.Invoke(message);

        public void ShowFeedback(string message, bool isError) =>
            _showFeedback?.Invoke(message, isError);

        public void ClearErrors()
        {
            _fieldErrors.ClearAll();
            _onClear?.Invoke();
        }
    }
}
