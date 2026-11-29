#nullable enable
using DVLD.Contracts.Auth;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public static class ErrorResponseExtensions
    {
        public static IReadOnlyList<string> GetMessages(this ErrorResponse? error) =>
            ApiErrorMapper.GetMessages(error);

        public static string ToDisplayMessage(this ErrorResponse? error, string fallback)
        {
            IReadOnlyList<string> messages = error.GetMessages();

            return messages.Count switch
            {
                0 => fallback,
                1 => messages[0],
                _ => string.Join(Environment.NewLine, messages.Select(m => $"• {m}"))
            };
        }

        public static string GetErrorMessage(this ApiResponse? response, string fallback) =>
            response?.Error.ToDisplayMessage(fallback) ?? fallback;
    }
}

