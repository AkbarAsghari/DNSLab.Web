namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ClientVersionInfoResponse(
    string Version,
    string Target,
    IReadOnlyList<string> ChangeLogs);
