namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ClientVersionRequest(
    string Target,
    string? Version);
