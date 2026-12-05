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

        public static FormErrorSet Create(
            IEnumerable<(string? Field, string Message)> entries,
            string fallbackMessage = "Please review the form and try again.")
        {
            ArgumentNullException.ThrowIfNull(entries);

            var fieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>();
            HashSet<string>? seenGlobal = null;

            foreach ((string? field, string message) in entries)
            {
                if (string.IsNullOrWhiteSpace(message))
                    continue;

                string trimmed = message.Trim();
                if (!string.IsNullOrWhiteSpace(field))
                {
                    fieldErrors.TryAdd(field.Trim(), trimmed);
                }
                else
                {
                    seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                    if (seenGlobal.Add(trimmed))
                        globalErrors.Add(trimmed);
                }
            }

            if (fieldErrors.Count == 0 && globalErrors.Count == 0 && !string.IsNullOrWhiteSpace(fallbackMessage))
                globalErrors.Add(fallbackMessage.Trim());

            return fieldErrors.Count == 0 && globalErrors.Count == 0
                ? Empty
                : new FormErrorSet(fieldErrors, globalErrors, fallbackMessage);
        }
    }
}
