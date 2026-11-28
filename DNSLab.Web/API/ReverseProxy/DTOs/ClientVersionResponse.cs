namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ClientVersionResponse(
    bool Available,
    bool ForceUpdate,
    IReadOnlyList<ClientVersionInfoResponse> Versions);
