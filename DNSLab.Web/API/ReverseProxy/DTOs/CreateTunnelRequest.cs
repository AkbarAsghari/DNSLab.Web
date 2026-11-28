using DNSLab.Web.API.ReverseProxy.Enums;

namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record CreateTunnelRequest(
    TunnelType Type,
    int LocalPort,
    string Token,
    string? RemoteAddress = null);
