using Abra.Web2Lead.Api.Models;
using Abra.Web2Lead.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Abra.Web2Lead.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class LeadsController : ControllerBase
    {
        private readonly ILeadService _leadService;
        private readonly ILogger<LeadsController> _logger;

        public LeadsController(
            ILeadService leadService,
            ILogger<LeadsController> logger)
        {
            _leadService = leadService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType<CreateLeadResponse>(
            StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(
            StatusCodes.Status400BadRequest)]
        [ProducesResponseType<CreateLeadResponse>(
            StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CreateLeadResponse>> CreateLead(
            [FromBody] CreateLeadRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var leadId = await _leadService.CreateLeadAsync(
                    request,
                    cancellationToken);

                var response = new CreateLeadResponse
                {
                    Success = true,
                    Message = "Lead created successfully.",
                    LeadId = leadId
                };

                return CreatedAtAction(
                    nameof(CreateLead),
                    new { id = leadId },
                    response);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to create Lead for email {Email}",
                    request.Email);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new CreateLeadResponse
                    {
                        Success = false,
                        Message = "An error occurred while creating the lead."
                    });
            }
        }
    }
}
