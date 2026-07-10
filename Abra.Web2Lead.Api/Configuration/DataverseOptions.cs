namespace Abra.Web2Lead.Api.Configuration
{
    public sealed class DataverseOptions
    {
        public const string SectionName = "Dataverse";

        public required string EnvironmentUrl { get; init; }
        public required string TenantId { get; init; }
        public required string ClientId { get; init; }
        public required string ClientSecret { get; init; }
    }
}
