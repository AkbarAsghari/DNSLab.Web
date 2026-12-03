using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.ReverseProxy.DTOs;

namespace DNSLab.Web.API.ReverseProxy;

public interface IReverseProxyApiClient
{
    Task<Result<string>> GetClientTokenAsync(
        CancellationToken cancellationToken = default);

    Task<Result<string>> RevokeClientTokenAsync(
        CancellationToken cancellationToken = default);

    Task<Result<List<ReverseProxyTunnelResponse>>> GetActiveTunnelsAsync(
        CancellationToken cancellationToken = default);
}
