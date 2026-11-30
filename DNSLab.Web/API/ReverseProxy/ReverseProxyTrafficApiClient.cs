using DNSLab.Web.API.Abstractions;
using DNSLab.Web.API.Billing.DTOs;
using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.ReverseProxy.DTOs;

namespace DNSLab.Web.API.ReverseProxy;

public class ReverseProxyTrafficApiClient(IApiClient apiClient) : IReverseProxyTrafficApiClient
{
    const string _Prefix = "api/reverseproxytraffic/";

    public Task<Result<List<ReverseProxyTrafficResponse>>> GetCurrentTrafficsAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<ReverseProxyTrafficResponse>>(
            $"{_Prefix}GetCurrentTraffics",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<InvoiceCreationResponse>> PurchaseAdditionalTrafficAsync(PurchaseAdditionalTrafficRequest request, CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync<PurchaseAdditionalTrafficRequest,InvoiceCreationResponse>(
            $"{_Prefix}PurchaseAdditionalTraffic",
            request,
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }
}
