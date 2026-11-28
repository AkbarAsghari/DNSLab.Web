using DNSLab.Web.API.Billing.DTOs;
using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.ReverseProxy.DTOs;

namespace DNSLab.Web.API.ReverseProxy;

public interface IReverseProxyTrafficApiClient
{
    Task<Result<List<ReverseProxyTrafficResponse>>> GetCurrentTrafficsAsync(
       CancellationToken cancellationToken = default);

    Task<Result<InvoiceCreationResponse>> PurchaseAdditionalTrafficAsync(
        PurchaseAdditionalTrafficRequest request,
        CancellationToken cancellationToken = default);
}
