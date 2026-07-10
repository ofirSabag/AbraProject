using Abra.Web2Lead.Api.Models;
using Microsoft.PowerPlatform.Dataverse.Client;
using Microsoft.Xrm.Sdk;

namespace Abra.Web2Lead.Api.Services
{
    public sealed class DataverseLeadService : ILeadService
    {
        private readonly ServiceClient _serviceClient;
        private readonly ILogger<DataverseLeadService> _logger;

        public DataverseLeadService(
            ServiceClient serviceClient,
            ILogger<DataverseLeadService> logger)
        {
            _serviceClient = serviceClient;
            _logger = logger;
        }

        public async Task<Guid> CreateLeadAsync(
            CreateLeadRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var lead = new Entity("lead")
            {
                ["emailaddress1"] = request.Email.Trim()
            };

            SetIfNotEmpty(lead, "firstname", request.FirstName);
            SetIfNotEmpty(lead, "lastname", request.LastName);
            SetIfNotEmpty(lead, "companyname", request.CompanyName);
            SetIfNotEmpty(lead, "os_s_lead_details", request.InquiryDetails);

            if (request.Sector.HasValue)
            {
                lead["os_p_sector"] = new OptionSetValue(
                    MapSectorToDataverseValue(request.Sector.Value));
            }

            _logger.LogInformation(
                "Creating Lead in Dataverse for email {Email}",
                request.Email);

            var leadId = await _serviceClient.CreateAsync(lead, cancellationToken);

            _logger.LogInformation(
                "Lead {LeadId} created successfully",
                leadId);

            return leadId;
        }

        private static void SetIfNotEmpty(
            Entity entity,
            string attributeName,
            string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                entity[attributeName] = value.Trim();
            }
        }

        private static int MapSectorToDataverseValue(LeadSector sector)
        {
            return sector switch
            {
                LeadSector.Security => 125320000,
                LeadSector.LocalAuthorities => 125320001,
                LeadSector.Other => 125320002,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(sector),
                    sector,
                    "Unsupported sector value.")
            };
        }
    }
}
