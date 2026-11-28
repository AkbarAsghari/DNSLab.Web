namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ImportTunnelConfigsResponse(
    ReverseProxyConfigResponse? Config,
    IReadOnlyList<string> Errors);
