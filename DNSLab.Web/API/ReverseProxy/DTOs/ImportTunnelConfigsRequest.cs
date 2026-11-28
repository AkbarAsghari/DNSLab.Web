namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ImportTunnelConfigsRequest(
    string AuthToken,
    IReadOnlyList<ImportedTunnelRequest> Tunnels);
