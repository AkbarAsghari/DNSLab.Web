namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ReverseProxyConfigResponse(
    string ServerAddress,
    string? TcpAddress,
    string? UdpAddress,
    string? HttpAddress,
    int ServerPort,
    string AuthToken,
    IReadOnlyList<ReverseProxyTunnelResponse> Tunnels);
