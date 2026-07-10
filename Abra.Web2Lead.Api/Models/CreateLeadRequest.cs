using System.ComponentModel.DataAnnotations;

namespace Abra.Web2Lead.Api.Models
{
    public sealed class CreateLeadRequest
    {
        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email format is invalid.")]
        public string Email { get; init; } = string.Empty;

        public string? CompanyName { get; init; }

        public LeadSector? Sector { get; init; }

        public string? InquiryDetails { get; init; }
    }
}
