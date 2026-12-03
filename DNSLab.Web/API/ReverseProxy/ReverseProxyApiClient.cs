using DNSLab.Web.API.Abstractions;
using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.ReverseProxy.DTOs;

namespace DNSLab.Web.API.ReverseProxy;

public class ReverseProxyApiClient(IApiClient apiClient) : IReverseProxyApiClient
{
    const string _Prefix = "api/reverseproxy/";

    public Task<Result<List<ReverseProxyTunnelResponse>>> GetActiveTunnelsAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<ReverseProxyTunnelResponse>>(
            $"{_Prefix}GetActiveTunnels",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<string>> GetClientTokenAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<string>(
            $"{_Prefix}GetClientToken",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }

    public Task<Result<string>> RevokeClientTokenAsync(CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<string>(
            $"{_Prefix}RevokeClientToken",
            new ApiRequestOptions { RequiresAuthentication = true },
            cancellationToken);
    }
}
