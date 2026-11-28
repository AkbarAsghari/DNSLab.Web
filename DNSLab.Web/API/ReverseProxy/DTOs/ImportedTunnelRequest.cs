namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ImportedTunnelRequest(
    string Proto,
    string Addr,
    string? RemoteAddr,
    string? Domain);
