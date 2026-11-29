#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace DVLD.WinForms.Shared.Validation
{
    public sealed class FormErrorSet
    {
        private static readonly IReadOnlyDictionary<string, string> EmptyFields =
            new Dictionary<string, string>(0, StringComparer.OrdinalIgnoreCase);

        public static FormErrorSet Empty { get; } =
            new(EmptyFields, Array.Empty<string>(), string.Empty);

        public FormErrorSet(
            IReadOnlyDictionary<string, string> fieldErrors,
            IReadOnlyList<string> globalErrors,
            string fallbackMessage = "Please review the form and try again.")
        {
            ArgumentNullException.ThrowIfNull(fieldErrors);
            ArgumentNullException.ThrowIfNull(globalErrors);

            FieldErrors = fieldErrors;
            GlobalErrors = globalErrors;
            FallbackMessage = fallbackMessage ?? string.Empty;
        }

        public IReadOnlyDictionary<string, string> FieldErrors { get; }

        public IReadOnlyList<string> GlobalErrors { get; }

        public string FallbackMessage { get; }

        public bool HasErrors => FieldErrors.Count > 0 || GlobalErrors.Count > 0;

        public string? PrimaryMessage =>
            GlobalErrors.Count > 0
                ? GlobalErrors[0]
                : FieldErrors.Count > 0
                    ? FieldErrors.Values.First()
                    : null;

        public static FormErrorSet FromGlobal(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return Empty;

            string trimmed = message.Trim();
            return new FormErrorSet(EmptyFields, new[] { trimmed }, trimmed);
        }

        public static FormErrorSet FromField(string fieldKey, string message)
        {
            if (string.IsNullOrWhiteSpace(fieldKey) || string.IsNullOrWhiteSpace(message))
                return Empty;

            var fields = new Dictionary<string, string>(1, StringComparer.OrdinalIgnoreCase)
            {
                [fieldKey.Trim()] = message.Trim()
            };

            return new FormErrorSet(fields, Array.Empty<string>(), message.Trim());
        }

        public static FormErrorSet FromFluentValidation(
            FluentValidation.Results.ValidationResult result,
            string fallbackMessage = "Please review the form and try again.")
        {
            ArgumentNullException.ThrowIfNull(result);

            if (result.IsValid)
                return Empty;

            var fieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>();
            HashSet<string>? seenGlobal = null;

            foreach (var failure in result.Errors)
            {
                if (failure is null || string.IsNullOrWhiteSpace(failure.ErrorMessage))
                    continue;

                string message = failure.ErrorMessage.Trim();
                if (!string.IsNullOrWhiteSpace(failure.PropertyName))
                {
                    fieldErrors.TryAdd(failure.PropertyName.Trim(), message);
                }
                else
                {
                    seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                    if (seenGlobal.Add(message))
                        globalErrors.Add(message);
                }
            }

            if (fieldErrors.Count == 0 && globalErrors.Count == 0 && !string.IsNullOrWhiteSpace(fallbackMessage))
                globalErrors.Add(fallbackMessage.Trim());

            return fieldErrors.Count == 0 && globalErrors.Count == 0
                ? Empty
                : new FormErrorSet(fieldErrors, globalErrors, fallbackMessage);
        }

        public static FormErrorSet FromValidationResult(
            ValidationResult result,
            string fallbackMessage = "Please review the form and try again.")
        {
            ArgumentNullException.ThrowIfNull(result);

            if (result.IsValid)
                return Empty;

            var fieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>();
            HashSet<string>? seenGlobal = null;

            foreach (ValidationError error in result.Errors)
            {
                if (string.IsNullOrWhiteSpace(error.Message))
                    continue;

                string message = error.Message.Trim();
                if (!string.IsNullOrWhiteSpace(error.Field))
                {
                    fieldErrors.TryAdd(error.Field.Trim(), message);
                }
                else
                {
                    seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                    if (seenGlobal.Add(message))
                        globalErrors.Add(message);
                }
            }

            if (fieldErrors.Count == 0 && globalErrors.Count == 0)
            {
                string fallback = string.IsNullOrWhiteSpace(result.ErrorMessage)
                    ? fallbackMessage
                    : result.ErrorMessage;
                if (!string.IsNullOrWhiteSpace(fallback))
                    globalErrors.Add(fallback.Trim());
            }

            return fieldErrors.Count == 0 && globalErrors.Count == 0
                ? Empty
                : new FormErrorSet(fieldErrors, globalErrors, fallbackMessage);
        }

        public static string FormatRemainingMessage(int remainingCount, string actionVerb = "saving") =>
            remainingCount == 1
                ? $"Please fix the highlighted field before {actionVerb}."
                : $"Please fix the {remainingCount} highlighted fields before {actionVerb}.";

        public static string FormatFooterSummary(
            int mappedFieldCount,
            string? singleFieldMessage,
            IReadOnlyList<string> globalErrors,
            string fallbackMessage,
            string actionVerb = "saving") =>
            (mappedFieldCount, globalErrors.Count) switch
            {
                (1, 0) => singleFieldMessage ?? fallbackMessage,
                (> 1, 0) => FormatRemainingMessage(mappedFieldCount, actionVerb),
                (> 0, > 0) => "Please review the highlighted fields and alert message above.",
                (0, > 0) => string.Join(" • ", globalErrors),
                _ => fallbackMessage
            };
    }
}
