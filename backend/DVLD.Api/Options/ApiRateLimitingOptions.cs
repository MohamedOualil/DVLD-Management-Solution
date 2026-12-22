namespace DVLD.Api.Options
{
    public sealed class ApiRateLimitingOptions
    {
        public const string SectionName = "RateLimiting";

        public FixedWindowPolicyOptions Global { get; init; } = new()
        {
            PermitLimit = 100,
            WindowSeconds = 60,
            QueueLimit = 2
        };

        public SlidingWindowPolicyOptions Auth { get; init; } = new()
        {
            PermitLimit = 20,
            WindowSeconds = 60,
            SegmentsPerWindow = 4,
            QueueLimit = 0
        };

        public FixedWindowPolicyOptions User { get; init; } = new()
        {
            PermitLimit = 60,
            WindowSeconds = 60,
            QueueLimit = 2
        };

        public FixedWindowPolicyOptions Public { get; init; } = new()
        {
            PermitLimit = 20,
            WindowSeconds = 60,
            QueueLimit = 0
        };

        public sealed class FixedWindowPolicyOptions
        {
            public int PermitLimit { get; init; } = 60;
            public int WindowSeconds { get; init; } = 60;
            public int QueueLimit { get; init; }
        }

        public sealed class SlidingWindowPolicyOptions
        {
            public int PermitLimit { get; init; } = 20;
            public int WindowSeconds { get; init; } = 60;
            public int SegmentsPerWindow { get; init; } = 4;
            public int QueueLimit { get; init; }
        }
    }
}

