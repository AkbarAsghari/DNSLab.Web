using DNSLab.Web.API.Abstractions;
using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.Tool.DTOs;

namespace DNSLab.Web.API.Tool;

public class ToolApiClient(IApiClient apiClient) : IToolApiClient
{
    const string _Prefix = "api/tool/";

    public Task<Result<DnsQueryResponse>> DnsQueryAsync(DnsQueryRequest request, CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<DnsQueryRequest, DnsQueryResponse>(
            $"{_Prefix}DnsQuery",
            request,
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }

    public Task<Result<PingResponse>> PingAsync(PingRequest request, CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<PingRequest, PingResponse>(
            $"{_Prefix}Ping",
            request,
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }

    public Task<Result<PortAvailabilityCheckerResponse>> PortAvailabilityCheckerAsync(PortAvailabilityCheckerRequest request, CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<PortAvailabilityCheckerRequest, PortAvailabilityCheckerResponse>(
            $"{_Prefix}PortAvailabilityChecker",
            request,
            new ApiRequestOptions { RequiresAuthentication = false },
            cancellationToken);
    }
}
