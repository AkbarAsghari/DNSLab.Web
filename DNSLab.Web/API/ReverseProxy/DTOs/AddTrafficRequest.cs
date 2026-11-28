using DNSLab.Web.API.ReverseProxy.Enums;

namespace DNSLab.Web.API.ReverseProxy.DTOs;

public record AddTrafficRequest(
    Guid UserId,
    Guid SubscriptionId,
    ReverseProxyTrafficType Type,
    DateTime FromDate,
    DateTime ToDate,
    long Traffic,
    long RemainTraffic);