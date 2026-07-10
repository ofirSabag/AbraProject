using Abra.Web2Lead.Api.Models;

namespace Abra.Web2Lead.Api.Services
{
    public interface ILeadService
    {
        Task<Guid> CreateLeadAsync(
        CreateLeadRequest request,
        CancellationToken cancellationToken = default);
    }
}
