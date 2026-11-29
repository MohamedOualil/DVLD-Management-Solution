#nullable enable
using DVLD.Contracts.Auth;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Shared.Validation
{
    public static class ApiErrorMapper
    {
        public static FormErrorSet Map(ErrorResponse? errorResponse, string fallbackMessage)
        {
            var fieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>();
            HashSet<string>? seenGlobal = null;

            ForEachError(errorResponse, (field, message) =>
            {
                if (!string.IsNullOrWhiteSpace(field))
                {
                    fieldErrors.TryAdd(field.Trim(), message);
                }
                else
                {
                    seenGlobal ??= new HashSet<string>(StringComparer.Ordinal);
                    if (seenGlobal.Add(message))
                        globalErrors.Add(message);
                }
            });

            if (fieldErrors.Count == 0 && globalErrors.Count == 0 && !string.IsNullOrWhiteSpace(fallbackMessage))
                globalErrors.Add(fallbackMessage.Trim());

            return fieldErrors.Count == 0 && globalErrors.Count == 0
                ? FormErrorSet.Empty
                : new FormErrorSet(fieldErrors, globalErrors, fallbackMessage);
        }

        public static (Dictionary<string, string> FieldErrors, List<string> GlobalErrors) Partition(
            ErrorResponse? errorResponse,
            string fallbackMessage)
        {
            FormErrorSet errorSet = Map(errorResponse, fallbackMessage);
            var fieldErrors = new Dictionary<string, string>(errorSet.FieldErrors, StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>(errorSet.GlobalErrors);
            return (fieldErrors, globalErrors);
        }

        public static IReadOnlyList<string> GetMessages(ErrorResponse? errorResponse)
        {
            if (errorResponse is null)
                return Array.Empty<string>();

            var messages = new List<string>();
            HashSet<string>? seen = null;

            ForEachError(errorResponse, (_, message) =>
            {
                seen ??= new HashSet<string>(StringComparer.Ordinal);
                if (seen.Add(message))
                    messages.Add(message);
            });

            return messages.Count == 0 ? Array.Empty<string>() : messages.ToArray();
        }

        private static void ForEachError(ErrorResponse? errorResponse, Action<string?, string> onEntry)
        {
            if (errorResponse is null)
                return;

            if (errorResponse.ErrorDetails is { Count: > 0 })
            {
                foreach (ErrorDetail detail in errorResponse.ErrorDetails)
                {
                    if (!string.IsNullOrWhiteSpace(detail.Message))
                        onEntry(detail.Field, detail.Message.Trim());
                }

                return;
            }

            if (errorResponse.Errors is { Count: > 0 })
            {
                foreach ((string field, string[] messages) in errorResponse.Errors)
                {
                    if (messages is null)
                        continue;

                    foreach (string message in messages)
                    {
                        if (!string.IsNullOrWhiteSpace(message))
                            onEntry(field, message.Trim());
                    }
                }

                return;
            }

            if (!string.IsNullOrWhiteSpace(errorResponse.Detail))
            {
                onEntry(null, errorResponse.Detail.Trim());
                return;
            }

            if (!string.IsNullOrWhiteSpace(errorResponse.Title))
                onEntry(null, errorResponse.Title.Trim());
        }
    }
}
