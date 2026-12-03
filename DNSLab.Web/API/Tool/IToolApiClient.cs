using DNSLab.Web.API.Common.Result;
using DNSLab.Web.API.Tool.DTOs;

namespace DNSLab.Web.API.Tool;

public interface IToolApiClient
{
    Task<Result<DnsQueryResponse>> DnsQueryAsync(
        DnsQueryRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<PingResponse>> PingAsync(
        PingRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<PortAvailabilityCheckerResponse>> PortAvailabilityCheckerAsync(
        PortAvailabilityCheckerRequest request,
        CancellationToken cancellationToken = default);
}
