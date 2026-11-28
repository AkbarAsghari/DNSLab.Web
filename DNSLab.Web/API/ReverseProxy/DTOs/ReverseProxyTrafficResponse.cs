using DNSLab.Web.API.ReverseProxy.Enums;

namespace DNSLab.Web.API.ReverseProxy.DTOs;

public sealed record ReverseProxyTrafficResponse(
    Guid Id,
    long Traffic,
    long RemainTraffic,
    ReverseProxyTrafficType Type,
    DateTime? FromDate,
    DateTime? ToDate);
