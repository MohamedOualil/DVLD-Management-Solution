using System;
using System.Collections.Generic;

namespace DVLD.Contracts.Auth
{
    public sealed class ErrorResponse
    {
        public string? Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Status { get; set; }
        public string? Detail { get; set; }
        public string? Instance { get; set; }

        public Dictionary<string, string[]> Errors { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public List<ErrorDetail> ErrorDetails { get; set; } = new();
    }

    public sealed class ErrorDetail
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Field { get; set; }
    }
}
