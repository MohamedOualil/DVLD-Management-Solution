namespace DVLD.Api.Options
{
    public sealed class ApiCorsOptions
    {
        public const string SectionName = "Cors";

        public string[] AllowedOrigins { get; init; } =
        [
            "https://localhost:7261",
            "http://localhost:5244"
        ];
    }
}

