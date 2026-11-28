using DNSLab.Web.API.ReverseProxy.Enums;

namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ReverseProxyTunnelResponse(
    Guid Id,
    TunnelType Type,
    int LocalPort,
    string? LocalIp,
    string? ClientPublicIp,
    bool IsOnline,
    int? RemotePort,
    string? RemoteAddress);
