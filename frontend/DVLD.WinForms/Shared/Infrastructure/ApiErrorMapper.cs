#nullable enable
using DVLD.Contracts.Auth;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public static class ApiErrorMapper
    {
        public static FormErrorSet Map(ErrorResponse? errorResponse, string fallbackMessage) =>
            FormErrorSet.Create(ExtractEntries(errorResponse), fallbackMessage);

        public static IReadOnlyList<string> GetMessages(ErrorResponse? errorResponse)
        {
            if (errorResponse is null)
                return Array.Empty<string>();

            var messages = new List<string>();
            HashSet<string>? seen = null;

            foreach ((_, string message) in ExtractEntries(errorResponse))
            {
                seen ??= new HashSet<string>(StringComparer.Ordinal);
                if (seen.Add(message))
                    messages.Add(message);
            }

            return messages.Count == 0 ? Array.Empty<string>() : messages.ToArray();
        }

        private static IEnumerable<(string? Field, string Message)> ExtractEntries(ErrorResponse? errorResponse)
        {
            if (errorResponse is null)
                yield break;

            if (errorResponse.ErrorDetails is { Count: > 0 })
            {
                foreach (ErrorDetail detail in errorResponse.ErrorDetails)
                {
                    if (!string.IsNullOrWhiteSpace(detail.Message))
                        yield return (detail.Field, detail.Message.Trim());
                }

                yield break;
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
                            yield return (field, message.Trim());
                    }
                }

                yield break;
            }

            if (!string.IsNullOrWhiteSpace(errorResponse.Detail))
            {
                yield return (null, errorResponse.Detail.Trim());
                yield break;
            }

            if (!string.IsNullOrWhiteSpace(errorResponse.Title))
                yield return (null, errorResponse.Title.Trim());
        }
    }
}
