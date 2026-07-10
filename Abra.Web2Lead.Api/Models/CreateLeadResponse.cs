namespace Abra.Web2Lead.Api.Models
{
    public sealed class CreateLeadResponse
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public Guid? LeadId { get; init; }
    }
}
